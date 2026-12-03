using System;
using System.Net.Http;
using HomeNet.Infrastructure.Shared.Diagnostics;
using HomeNet.Infrastructure.Shared.Diagnostics.EventInspector;
using HomeNet.Infrastructure.Shared.Interfaces.Diagnostics;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNet.Infrastructure.Shared.Routing;
using HomeNet.Network.Api;
using HomeNet.Network.ApiClient;
using HomeNet.Network.Handlers;
using HomeNet.Network.SignalRListeners;
using HomeNetCore.Interfaces.Diagnostics;
using HomeNetCore.Interfaces.Services;
using HomeNetOrm.Infrastructure;
using HomeNetOrm.Interfaces.Repositories;
using HomeNetOrm.Schemes;
using HomeNetPresentation.Services;
using HomeNetPresentation.ViewModels.AdminViews;
using HomeNetPresentation.ViewModels.MainViews;
using HomeNetServices.Diagnostics;
using HomeNetServices.Identity;
using HomeNetUI.Shared.Animators;
using Microsoft.Extensions.DependencyInjection;

namespace HomeNet.AdminApp.DI
{
    public static class AdminCompositionRoot
    {
        private static IServiceProvider? _services;
        public static IServiceProvider Services => _services
            ?? throw new InvalidOperationException("AdminCompositionRoot не инициализирован.");

        public static void Initialize(string apiBaseUrl, string sqliteConn)
        {
            var sc = new ServiceCollection();

            // 1. Инфраструктура и шина событий
            sc.AddSingleton<EventBusInspector>();
            sc.AddSingleton<IEventInspector>(sp => sp.GetRequiredService<EventBusInspector>());
            sc.AddSingleton<IEventBus, EventBus>();
            sc.AddSingleton<WidescreenWindowAnimator>();
            sc.AddSingleton<MinimizeWindowAnimator>();
            sc.AddSingleton<CloseWindowAnimator>();

            sc.AddSingleton<ILogQueueManager>(sp =>
            {
                var q = new LogQueueManager(sp.GetRequiredService<IEventBus>(), 1);
                q.SetReady();
                return q;
            });

            sc.AddSingleton<ICastomLogger>(sp => new AggregateLogger(
                new HtmlLogger("admin_debug"),
                new QueueLogger(entry => sp.GetRequiredService<ILogQueueManager>().WriteLog(entry))
            ));

            // 2. Временная локальная БД (пока SeedUsersViewModel и TableUsersViewModel просят IUserRepo,
            // позже заменим на админский API-репозиторий / EF Core кэш)
            sc.AddSingleton<DbEngine>(sp =>
            {
                Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
                var schemas = new LocalMessengerSchemaModule().GetSchemas();
                var engine = new DbEngine(DbEngineType.SQLiteSQLClient, sqliteConn, schemas, sp.GetRequiredService<ICastomLogger>());
                engine.InitializeRepositories(sp.GetRequiredService<IEventBus>());
                return engine;
            });
            sc.AddSingleton<IUserRepo>(sp => sp.GetRequiredService<DbEngine>().Repositories.GetRepository<IUserRepo>());

            // 3. Сеть и SignalR
            sc.AddSingleton<HttpClient>(sp =>
            {
                var handler = new ConnectionStatusHandler(sp.GetRequiredService<IEventBus>())
                {
                    InnerHandler = new HttpClientHandler()
                };
                return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl), Timeout = TimeSpan.FromSeconds(10) };
            });

            sc.AddSingleton<ServerHealthMonitor>();
            sc.AddSingleton<IUserApiClient, UserApiClient>();
            sc.AddSingleton<IDeleteService, DeleteService>();

            sc.AddSingleton<SignalRHubClient>(sp =>
            {
                var logger = sp.GetRequiredService<ICastomLogger>();
                var bus = sp.GetRequiredService<IEventBus>();
                var handlers = new IHubHandler[] { new UserHubHandler(logger, bus) };
                return new SignalRHubClient(apiBaseUrl, logger, bus, handlers);
            });

            // 4. Навигация и ViewModel админки (все Singleton)
            sc.AddSingleton<BaseNavigationState>();
            sc.AddSingleton<AdminNavigationManager>();
            sc.AddSingleton<AdminVm>();
            sc.AddSingleton<TableUsersViewModel>();
            sc.AddSingleton<DeleteUsersViewModel>();
            sc.AddSingleton<TerminalLogsViewModel>();
            sc.AddSingleton<InspectorViewModel>();
            sc.AddSingleton<SeedUsersViewModel>();
            sc.AddSingleton<StatusBarViewModel>();
            sc.AddSingleton<SystemButtonsViewModel>();
            sc.AddSingleton<TitleBarViewModel>();

            _services = sc.BuildServiceProvider();

            // 🔥 ПРОГРЕВ ПОДПИСЧИКОВ: принудительно создаём VM при старте, чтобы они подписались на EventBus!
            WarmUpSubscribers(_services);

            _services.GetRequiredService<ICastomLogger>().LogInfo("[AdminApp] DI-контейнер успешно собран.");
        }

        private static void WarmUpSubscribers(IServiceProvider sp)
        {
            _ = sp.GetRequiredService<AdminNavigationManager>();
            _ = sp.GetRequiredService<AdminVm>();
            _ = sp.GetRequiredService<TableUsersViewModel>();
            _ = sp.GetRequiredService<DeleteUsersViewModel>();
            _ = sp.GetRequiredService<TerminalLogsViewModel>();
            _ = sp.GetRequiredService<InspectorViewModel>();
            _ = sp.GetRequiredService<SeedUsersViewModel>();
            _ = sp.GetRequiredService<StatusBarViewModel>();
            _ = sp.GetRequiredService<ServerHealthMonitor>();
            _ = sp.GetRequiredService<WidescreenWindowAnimator>();
            _ = sp.GetRequiredService<MinimizeWindowAnimator>();
            _ = sp.GetRequiredService<CloseWindowAnimator>();
        }
        
       
    }
}

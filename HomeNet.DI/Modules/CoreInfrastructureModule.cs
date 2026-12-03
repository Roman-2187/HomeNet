using HomeNet.Infrastructure.Shared.Diagnostics;
using HomeNet.Infrastructure.Shared.Diagnostics.EventInspector;
using HomeNet.Infrastructure.Shared.Interfaces.Diagnostics;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNet.Infrastructure.Shared.Routing;

namespace HomeNet.DI.Modules
{
    public class CoreInfrastructureModule
    {
        public ICastomLogger Logger { get; }
        public EventBusInspector EventBusInspector { get; }
        public IEventBus EventBus { get; }
        

        public CoreInfrastructureModule()
        {
            // 🎯 Чистое имя лог-файла клиента без всяких .txt расширений
            const string clientLogName = "client_debug";

            EventBusInspector = new EventBusInspector();
            EventBus = new EventBus(EventBusInspector);
            


            // 🔥 Собираем трехствольный логгер для клиента: Консоль + HTML + Экран приложения!
            Logger = new AggregateLogger(
                new HtmlLogger(clientLogName)
            );

            

            // 5. Стреляем первым логом через обновленный интерфейс
            Logger.LogInfo("[Инфраструктура] Логгер успешно поднят и настроен.");
        }
    }
}
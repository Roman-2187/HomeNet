using HomeNetPresentation.ViewModels.AdminViews;
using HomeNetPresentation.ViewModels.MainViews;
using Microsoft.Extensions.DependencyInjection;
using HomeNetCore.Interfaces.ViewModels.MainZone;

namespace HomeNet.AdminApp.DI
{
    public class AdminComponentHub:IComponentHub
    {
        public AdminComponentHub() { }

        public AdminVm AdminVm => GetSafe<AdminVm>();
        public IMenuVm MenuVm => AdminVm;
        public TableUsersViewModel TableUsersViewModel => GetSafe<TableUsersViewModel>();
        public DeleteUsersViewModel DeleteUsersViewModel => GetSafe<DeleteUsersViewModel>();
        public TerminalLogsViewModel TerminalLogsViewModel => GetSafe<TerminalLogsViewModel>();
        public InspectorViewModel InspectorViewModel => GetSafe<InspectorViewModel>();
        public SeedUsersViewModel SeedUsersViewModel => GetSafe<SeedUsersViewModel>();

        // Общие вьюмодели окна (если будешь переносить шапку и статус-бар)
        public TitleBarViewModel TitleBarViewModel => GetSafe<TitleBarViewModel>();
        public SystemButtonsViewModel SystemButtonsViewModel => GetSafe<SystemButtonsViewModel>();
        public StatusBarViewModel StatusBarViewModel => GetSafe<StatusBarViewModel>();

        private static T GetSafe<T>() where T : class
        {
            try
            {
                return AdminCompositionRoot.Services.GetRequiredService<T>();
            }
            catch
            {
                return null!; // Чтобы дизайнер Rider не падал при предпросмотре XAML
            }
        }
    }
}
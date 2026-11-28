using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeNet.Infrastructure.Shared.Interfaces.Diagnostics;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNetCore.Enums.Navigation;
using HomeNetCore.Interfaces.ViewModels.MainZone;
using HomeNetCore.Interfaces.ViewModels.UserZone;
using HomeNetPresentation.ViewModels.MainViews;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IUserVm;

namespace HomeNetPresentation.ViewModels.ClientViews
{
    /// <summary>
    /// Тотально изолированная и чистая панель пользователя HomeNet.
    /// Больше не содержит внутри себя ссылки на другие вью-модели! 🧼
    /// </summary>
    public partial class UserViewModel : FormViewModelBase, IUserVm, IMenuViewModel
    {
        private readonly ICastomLogger _logger;

        [ObservableProperty]
        public partial ClientSubTab ActiveClientTab { get; set; } = ClientSubTab.None;

        [ObservableProperty]
        public partial bool IsMenuOpen { get; set; }

        [ObservableProperty]
        public partial string CurrentUserName { get; set; } = "Авторизация...";

        public UserViewModel(ICastomLogger logger, IEventBus eventBus) : base(eventBus, logger)
        {
            _logger = logger;
            EventBus.Subscribe<ClientTabChanged>(OnClientTabChanged);
        }

        [RelayCommand]
        private void ToggleMenu()
        {
            IsMenuOpen = !IsMenuOpen;
            _logger.LogDebug($"click on menu -> IsMenuOpen: {IsMenuOpen}");
        }


        [RelayCommand]
        private void CloseMenu() => IsMenuOpen = false;

        [RelayCommand]
        private void OpenProfile()
        {
            IsMenuOpen = false;
            EventBus.Publish(this, new OpenProfile());
        }

        [RelayCommand]
        private void Logout()
        {
            IsMenuOpen = false;
            _logger.LogInfo("[UserVM] Пользователь инициировал глобальный выход из системы.");
            EventBus.Publish(this, new LogoutClient());
        }

        private void OnClientTabChanged(ClientTabChanged? msg)
        {
            if (msg == null)
            {
                _logger.LogError("[UserVM] OnClientTabChanged вызван, но сообщение msg == NULL!");
                return;
            }

            IsMenuOpen = false; // Автоматически сворачиваем меню при любом переходе
            ActiveClientTab = msg.ActiveTab; 
            CurrentUserName = msg.User?.FirstName ?? "Авторизация...";
        }

        public override void Dispose()
        {
            base.Dispose();
            EventBus.Unsubscribe<ClientTabChanged>(OnClientTabChanged);
        }
    }

}

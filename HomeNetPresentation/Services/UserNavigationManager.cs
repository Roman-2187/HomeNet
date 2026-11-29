using CommunityToolkit.Mvvm.ComponentModel;
using HomeNet.Infrastructure.Shared.Interfaces.Diagnostics;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNet.Models.Shared.Entity;
using HomeNetCore.Enums.Navigation;
using HomeNetCore.Interfaces.ViewModels.MainZone;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IContactsVm;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IUserVm;

namespace HomeNetPresentation.Services
{
    /// <summary>
    /// Автономный менеджер навигации зоны пользователя мессенджера HomeNet.
    /// Рулит гостевыми экранами, мессенджером, профилем и чатами через шину событий. 🦾
    /// </summary>
    public sealed partial class UserNavigationManager : ObservableObject, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly ICastomLogger _logger;

        [ObservableProperty] public partial MainTab CurrentMainZone { get; set; } = MainTab.StartZone;
        [ObservableProperty] public partial ClientSubTab CurrentClientTab { get; set; } = ClientSubTab.None;
        [ObservableProperty] public partial UserEntity? CurrentUser { get; set; }

        public UserNavigationManager(IEventBus eventBus, ICastomLogger logger)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _eventBus.Subscribe<OpenAuth>(OnOpenAuthRequested);
            _eventBus.Subscribe<OpenRegistration>(OnOpenRegistrationRequested);
            _eventBus.Subscribe<OpenProfile>(OnOpenProfileRequested);
            _eventBus.Subscribe<BackToStartRequest>(OnBackToStartRequested);
            _eventBus.Subscribe<BackToMessengerRequest>(OnBackToMessengerRequested);
            _eventBus.Subscribe<UserSignedIn>(OnUserAuthenticatedRequested);
            _eventBus.Subscribe<UserSignedUp>(OnUserSignedUpRequested);
            _eventBus.Subscribe<FriendSelected>(OnFriendSelectedRequested);
            _eventBus.Subscribe<LogoutClient>(OnLogoutClientRequested);
        }

        private void OnOpenAuthRequested(OpenAuth msg)
        {
            CurrentMainZone = MainTab.ClientZone;
            CurrentClientTab = ClientSubTab.Authentication;
            PublishCurrentState();
            _logger.LogInfo($"[Navigator] Переход на экран входа: {CurrentClientTab}");
        }

        private void OnOpenRegistrationRequested(OpenRegistration msg)
        {
            CurrentMainZone = MainTab.ClientZone;
            CurrentClientTab = ClientSubTab.Registration;
            PublishCurrentState();
        }

        private void OnOpenProfileRequested(OpenProfile msg)
        {
            if (CurrentUser == null) return;

            CurrentMainZone = MainTab.ClientZone;
            CurrentClientTab = ClientSubTab.Profile;
            PublishCurrentState();

            _logger.LogInfo($"[Navigator] Открыт профиль пользователя: {CurrentUser.FirstName}");
        }

        private void OnBackToMessengerRequested(BackToMessengerRequest msg)
        {
            if (CurrentUser == null) return;

            CurrentMainZone = MainTab.ClientZone;
            CurrentClientTab = ClientSubTab.Messenger;
            PublishCurrentState();
        }

        private void OnBackToStartRequested(BackToStartRequest msg)
        {
            CurrentMainZone = MainTab.StartZone;
            CurrentClientTab = ClientSubTab.None;
            PublishCurrentState();
        }

        private void OnUserAuthenticatedRequested(UserSignedIn? msg)
        {
            if (msg?.User == null) return;

            CurrentUser = msg.User;
            CurrentMainZone = MainTab.ClientZone;
            CurrentClientTab = ClientSubTab.Messenger;
            PublishCurrentState();
        }

        private void OnUserSignedUpRequested(UserSignedUp? msg)
        {
            if (msg?.User == null) return;

            CurrentUser = msg.User;
            CurrentMainZone = MainTab.ClientZone;
            CurrentClientTab = ClientSubTab.Messenger;
            PublishCurrentState();
        }

        private void OnFriendSelectedRequested(FriendSelected? msg)
        {
            if (msg?.Friend == null) return;

            CurrentClientTab = ClientSubTab.Chat;
            PublishCurrentState();
        }

        private void OnLogoutClientRequested(LogoutClient msg)
        {
            CurrentUser = null;
            CurrentMainZone = MainTab.StartZone;
            CurrentClientTab = ClientSubTab.None;
            PublishCurrentState();
        }

        /// <summary>
        /// Публикует текущее состояние навигации (макро-зону и активную клиентскую вкладку) в шину событий.
        /// </summary>
        public void PublishCurrentState()
        {
            _eventBus.Publish(this, new ITitleBarVm.MacroZoneChanged(CurrentMainZone, CurrentClientTab));
            // Навигатор сам отдаёт и вкладку, и актуального юзера (при выходе там будет null)
            _eventBus.Publish(this, new ClientTabChanged(CurrentClientTab, CurrentUser));
        }


        public void Dispose()
        {
            _eventBus.Unsubscribe<OpenAuth>(OnOpenAuthRequested);
            _eventBus.Unsubscribe<OpenRegistration>(OnOpenRegistrationRequested);
            _eventBus.Unsubscribe<OpenProfile>(OnOpenProfileRequested);
            _eventBus.Unsubscribe<BackToStartRequest>(OnBackToStartRequested);
            _eventBus.Unsubscribe<BackToMessengerRequest>(OnBackToMessengerRequested);
            _eventBus.Unsubscribe<UserSignedIn>(OnUserAuthenticatedRequested);
            _eventBus.Unsubscribe<UserSignedUp>(OnUserSignedUpRequested);
            _eventBus.Unsubscribe<FriendSelected>(OnFriendSelectedRequested);
            _eventBus.Unsubscribe<LogoutClient>(OnLogoutClientRequested);
        }
    }
}

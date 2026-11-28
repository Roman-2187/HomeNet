using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNet.Models.Shared.Entity;
using HomeNetCore.Interfaces.Services;
using static HomeNetCore.Interfaces.ViewModels.MainZone.IStatusBarViewModel;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IUserVm;

namespace HomeNetPresentation.ViewModels.ClientViews
{
    public sealed partial class ProfileViewModel : ObservableObject, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly IProfileService _profileService;
        private CancellationTokenSource? _confirmResetCts;

        [ObservableProperty]
        public partial UserEntity? CurrentUser { get; set; }

        [ObservableProperty]
        public partial bool IsConfirmingDelete { get; set; }

        [ObservableProperty]
        public partial string DeleteButtonText { get; set; } = "УДАЛИТЬ ПРОФИЛЬ";

        [ObservableProperty]
        public partial bool IsBusy { get; set; }

        public ProfileViewModel(IEventBus eventBus, IProfileService profileService)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));

            // ОДНА подписка. Никаких входов, регистраций и выходов.
            _eventBus.Subscribe<ClientTabChanged>(OnClientTabChanged);
        }

        private void OnClientTabChanged(ClientTabChanged msg)
        {
            ResetConfirmation();
            CurrentUser = msg.User;
        }


      
       

        [RelayCommand]
        private void BackToMessenger()
        {
            ResetConfirmation();
            _eventBus.Publish(this, new BackToMessengerRequest());
        }
        
        
        [RelayCommand]
        private async Task DeleteProfileAsync()
        {
            if (CurrentUser == null || IsBusy) return;

            // Шаг 1: Защита от случайного мисклика (даём 4 секунды на подтверждение)
            if (!IsConfirmingDelete)
            {
                IsConfirmingDelete = true;
                DeleteButtonText = "ТОЧНО УДАЛИТЬ?";
                _= StartConfirmationTimeout();
                return;
            }

            // Шаг 2: Реальное удаление
            ResetConfirmation();
            IsBusy = true;

            try
            {
                var verdict = await _profileService.DeleteAccountAsync(CurrentUser.Id);

                if (verdict.IsValid)
                {
                    _eventBus.Publish(this, new TextChanged("[СИСТЕМА]: Профиль полностью удалён."));
                    _eventBus.Publish(this, new LogoutClient(IsAccountDeleted: true));

                }
                else
                {
                    _eventBus.Publish(this, new TextChanged($"[ОШИБКА ПРОФИЛЯ]: {verdict.ErrorMessage}"));
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task StartConfirmationTimeout()
        {
            _confirmResetCts?.Cancel();
            _confirmResetCts = new CancellationTokenSource();
            var token = _confirmResetCts.Token;

            try
            {
                await Task.Delay(4000, token);
                if (!token.IsCancellationRequested)
                    ResetConfirmation();
            }
            catch (TaskCanceledException) { }
        }

        private void ResetConfirmation()
        {
            _confirmResetCts?.Cancel();
            IsConfirmingDelete = false;
            DeleteButtonText = "УДАЛИТЬ ПРОФИЛЬ";
        }

        public void Dispose()
        {
            _confirmResetCts?.Cancel();
            _eventBus.Unsubscribe<ClientTabChanged>(OnClientTabChanged);
        }
    }
}



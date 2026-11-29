using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNet.Models.Shared.Entity;
using HomeNetCore.Interfaces.Services;
using HomeNetOrm.Interfaces.Repositories;
using System.Collections.ObjectModel;
using static HomeNetCore.Interfaces.ViewModels.MainZone.IStatusBarVm;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IContactsVm;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IUserVm;
using static HomeNetOrm.Interfaces.Repositories.IMessageRepo;

namespace HomeNetPresentation.ViewModels.ClientViews.Chat
{
    public sealed partial class ChatViewModel : ObservableObject, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly IMessageService _messageService;

        [ObservableProperty]
        public partial ChatStateModel State { get; set; } = new();

        [ObservableProperty]
        public partial ObservableCollection<MessageEntity> Messages { get; set; } = [];
        [ObservableProperty]
        public partial MessageEntity? SelectedMessage { get; set; }


        public ChatViewModel(IEventBus eventBus, IMessageService messageService)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
            _eventBus.Subscribe<UserSignedIn>(OnUserSignedIn);
            _eventBus.Subscribe<UserSignedUp>(OnUserSignedUp); 
            _eventBus.SubscribeAsync<FriendSelected>(OnFriendSelected);
            _eventBus.Subscribe<Saved>(OnMessageSaved);
            _eventBus.Subscribe<LogoutClient>(OnLogout);
            _eventBus.Subscribe<IUserRepo.SoftDeleted>(OnFriendSoftDeleted);
            _eventBus.Subscribe<SoftDeleted>(OnMessageSoftDeleted); // или Deleted — как назван рекорд в IMessageRepo
        }
        
        
        private void OnMessageSoftDeleted(SoftDeleted? msg)
        {
            if (msg == null) return;

            var target = Messages.FirstOrDefault(m => m.Id == msg.MessageId); 
            if (target == null) return;

            target.IsDeleted = true;
            target.Text = "Сообщение удалено";
            
            _eventBus.Publish(this, new TextChanged($" сообщение мягко удалено "));
            
            
        }


        private MessageEntity PrepareForUi(MessageEntity entity)
        {
            entity.IsOutgoing = entity.SenderId == State.CurrentUserId;
            if (entity.IsDeleted)
            {
                entity.Text = "Сообщение удалено";
            }
            return entity;
        }

        private void OnLogout(LogoutClient msg)
        {
            Messages.Clear();
            State.ResetSession();
        }

        private void OnUserSignedIn(UserSignedIn msg) => ApplyUserSession(msg.User.Id, msg.User.FirstName);

        private void OnUserSignedUp(UserSignedUp msg) => ApplyUserSession(msg.User.Id, msg.User.FirstName);

        private void ApplyUserSession(Guid? userId, string? firstName)
        {
            if (userId == null || userId == Guid.Empty) return;

            if (State.CurrentUserId != userId.Value)
            {
                Messages.Clear();
                State.ResetActiveChat();
            }

            State.CurrentUserId = userId.Value;
            State.CurrentUserName = firstName ?? "Вы";
        }

        private async Task OnFriendSelected(FriendSelected? msg)
        {
            if (msg?.Friend == null) return;

            State.CurrentUserId = msg.CurrentUserId;
            State.SelectedFriendId = msg.Friend.Id;
            State.SelectedFriendName = msg.Friend.FirstName ?? "Собеседник";
            State.IsSelectedFriendDeleted = msg.Friend.IsDeleted;
            State.IsChatOpen = true;
            Messages.Clear();

            try
            {
                var history = await _messageService.GetPrivateHistoryAsync(State.CurrentUserId, State.SelectedFriendId.Value);
                Messages = [.. history.Select(PrepareForUi)];
            }
            catch (Exception ex)
            {
                _eventBus.Publish(this, new TextChanged($"[ОШИБКА ИСТОРИИ]: {ex.Message}"));
            }
        }
        
        private void OnFriendSoftDeleted(IUserRepo.SoftDeleted? msg)
        {
            if (msg == null || msg.Id != State.SelectedFriendId) return;

            State.SelectedFriendName = msg.DeletedLabel;
            State.IsSelectedFriendDeleted = true;
            
            _eventBus.Publish(this, new TextChanged($" друг мягко удален "));
        }

        private void OnMessageSaved(Saved? msg)
        {
            if (State.IsSelectedFriendDeleted) return;
            if (msg?.Message == null || State.SelectedFriendId == null) return;

            var isCurrentChat =
                (msg.Message.SenderId == State.SelectedFriendId.Value && msg.Message.ReceiverId == State.CurrentUserId) ||
                (msg.Message.SenderId == State.CurrentUserId && msg.Message.ReceiverId == State.SelectedFriendId.Value);

            if (!isCurrentChat) return;

            if (Messages.All(m => m.Id != msg.Message.Id))
            {
                Messages.Add(PrepareForUi(msg.Message));
            }
        }
        
        [RelayCommand]
        private async Task SendMessageAsync()
        {
            
            var text = State.InputText.Trim();
            if (text.Length == 0 || State.SelectedFriendId is not { } friendId)
                return;

            State.InputText = string.Empty;

            var verdict = await _messageService.SendPrivateMessageAsync(State.CurrentUserId, friendId, text);

            if (!verdict.IsValid)
                _eventBus.Publish(this, new TextChanged($"[ОШИБКА ЧАТА]: {verdict.ErrorMessage}"));
        }

        [RelayCommand]
        private async Task DeleteMessageAsync(MessageEntity? message)
        {
            if (message == null || message.IsDeleted || !message.IsOutgoing) return;

            var verdict = await _messageService.DeleteMessageAsync(message.Id);

            if (verdict.IsValid)
            {
                message.IsDeleted = true;
                message.Text = "Сообщение удалено";
            }
            else
            {
                _eventBus.Publish(this, new TextChanged($"[ОШИБКА УДАЛЕНИЯ]: {verdict.ErrorMessage}"));
            }
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<UserSignedIn>(OnUserSignedIn);
            _eventBus.Unsubscribe<UserSignedUp>(OnUserSignedUp);
            _eventBus.UnsubscribeAsync<FriendSelected>(OnFriendSelected);
            _eventBus.Unsubscribe<Saved>(OnMessageSaved);
            _eventBus.Unsubscribe<LogoutClient>(OnLogout);
        }
    }
}


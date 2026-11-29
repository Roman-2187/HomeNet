using CommunityToolkit.Mvvm.ComponentModel;
using HomeNet.Infrastructure.Shared.Interfaces.Routing;
using HomeNet.Models.Shared.Entity;
using HomeNetCore.Interfaces.ViewModels.UserZone;
using System.Collections.ObjectModel;
using static HomeNetCore.Interfaces.ViewModels.AdminZone.IUsersTableVm;
using static HomeNetCore.Interfaces.ViewModels.MainZone.IStatusBarVm;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IContactsVm;
using static HomeNetCore.Interfaces.ViewModels.UserZone.IUserVm;
using static HomeNetOrm.Interfaces.Repositories.IUserRepo;

namespace HomeNetPresentation.ViewModels.ClientViews
{
    /// <summary>
    /// Реактивный список контактов HomeNet.
    /// Полностью отвязан от СУБД и логики навигации чата! 🧼
    /// </summary>
   public partial class ContactsViewModel : ObservableObject, IContactsVm, IDisposable
{
    private readonly IEventBus _eventBus;
    private Guid? _currentUserId;

    [ObservableProperty]
    public partial UserEntity? SelectedFriend { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<UserEntity> Friends { get; set; } = [];

    public ContactsViewModel(IEventBus eventBus)
    {
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));

        _eventBus.Subscribe<Refreshed>(OnUsersRefreshed);
        _eventBus.Subscribe<Inserted>(OnUserAdded);
        _eventBus.Subscribe<Deleted>(OnUserDeleted);
        _eventBus.Subscribe<ClientTabChanged>(OnClientTabChanged);
        _eventBus.Subscribe<SoftDeleted>(OnUserSoftDeleted);
    }

    private void OnClientTabChanged(ClientTabChanged msg)
    {
        // При выходе юзера чистим список контактов
        if (msg.User == null)
        {
            _currentUserId = null;
            Friends.Clear();
            return;
        }

        // При первом входе (или смене аккаунта) запоминаем ID и запрашиваем список друзей
        if (_currentUserId == msg.User.Id)
        {
            return;
        }

        _currentUserId = msg.User.Id;
        _eventBus.Publish(this, new RefreshRequest());
        _eventBus.Publish(this, new TextChanged("выполнен вход"));
    }

    private void OnUsersRefreshed(Refreshed msg)
    {
        var filtered = msg.Users
            .Where(u => _currentUserId == null || u.Id != _currentUserId.Value)
            .Select(u =>
            {
                u.FirstName ??= "Пользователь без имени";
                return u;
            });

        Friends = [.. filtered];
    }

    private void OnUserAdded(Inserted? msg)
    {
        if (msg?.User == null) return;
        if (_currentUserId != null && msg.User.Id == _currentUserId.Value) return;
        if (Friends.Any(f => f.Id == msg.User.Id)) return;

        msg.User.FirstName ??= "Пользователь без имени";
        Friends.Add(msg.User);
    }

    private void OnUserDeleted(Deleted? msg)
    {
        if (msg == null) return;
        var friendToRemove = Friends.FirstOrDefault(f => f.Id == msg.UserId);
        if (friendToRemove != null) Friends.Remove(friendToRemove);
    }
    
    private void OnUserSoftDeleted(SoftDeleted? msg)
    {
        if (msg == null) return;

        var friend = Friends.FirstOrDefault(f => f.Id == msg.Id);
        if (friend == null) return;

        friend.FirstName = msg.DeletedLabel; // "Удаленный пользователь"
        friend.LastName = null;
        friend.PhoneNumber = null;
        friend.Email = null;
        friend.IsDeleted = true; // <-- Дёрнет PropertyChanged, UI и селекторы обновятся сами!
    }


    partial void OnSelectedFriendChanged(UserEntity? value)
    {
        if (value == null) return;
        _eventBus.Publish(this, new FriendSelected(value, _currentUserId ?? Guid.Empty));
    }

    public void Dispose()
    {
        _eventBus.Unsubscribe<Refreshed>(OnUsersRefreshed);
        _eventBus.Unsubscribe<Inserted>(OnUserAdded);
        _eventBus.Unsubscribe<Deleted>(OnUserDeleted);
        _eventBus.Unsubscribe<ClientTabChanged>(OnClientTabChanged);
        _eventBus.Unsubscribe<SoftDeleted>(OnUserSoftDeleted);
    }
}

}

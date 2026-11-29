using HomeNet.Models.Shared.Entity;

namespace HomeNetCore.Interfaces.ViewModels.UserZone
{
    public interface IContactsVm
    {
        // Было: public record FriendSelected(UserEntity Friend);
        // Надо сделать:
        public record FriendSelected(UserEntity Friend, Guid CurrentUserId);

    }
}

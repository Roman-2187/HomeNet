using CommunityToolkit.Mvvm.Input;
using HomeNet.Models.Shared.Entity;
using HomeNetCore.Enums.Navigation;
using HomeNetCore.Interfaces.ViewModels.MainZone;
namespace HomeNetCore.Interfaces.ViewModels.UserZone
{
    public interface IUserVm: IMenuViewModel
    {

        IRelayCommand ToggleMenuCommand { get; }
        
        IRelayCommand CloseMenuCommand { get; }

        ClientSubTab ActiveClientTab { get; }

        public record OpenAuth;          
        public record OpenRegistration;  
        public record OpenProfile;

        public record BackToStart;   
        
        public sealed record BackToMessengerRequest;
      
       
      
        public sealed record LogoutClient(bool IsAccountDeleted = false);

 
        public sealed record ClientTabChanged(ClientSubTab ActiveTab, UserEntity? User);



     
        public record UserSignedIn(UserEntity User);

      
        public record UserSignedUp(UserEntity User);

    }
}

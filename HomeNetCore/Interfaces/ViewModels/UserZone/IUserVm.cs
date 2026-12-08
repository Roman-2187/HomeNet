using HomeNet.Models.Shared.Entity;
using HomeNetCore.Enums.Navigation;
using HomeNetCore.Interfaces.ViewModels.MainZone;
namespace HomeNetCore.Interfaces.ViewModels.UserZone
{
    public interface IUserVm: IMenuVm
    {
        public  ClientSubTab ActiveClientTab { get; set; }
        public record OpenAuth;    
        
        public record OpenRegistration;  
        
        public record OpenProfile;

        public record BackToStartRequest;   
        
        public sealed record BackToMessengerRequest;
        
        public sealed record LogoutClient;

 
        public sealed record ClientTabChanged(ClientSubTab ActiveTab, UserEntity? User);



     
        public record UserSignedIn(UserEntity User);

      
        public record UserSignedUp(UserEntity User);

    }
}

using CommunityToolkit.Mvvm.Input;

namespace HomeNetCore.Interfaces.ViewModels.MainZone
{
    
    public interface IMenuVm
    {
        IRelayCommand OpenMenuCommand { get; }
        
        IRelayCommand CloseMenuCommand { get; }
        
        bool IsMenuOpen { get; set; }
        
        IRelayCommand LogoutCommand { get; }
        
        IRelayCommand OpenProfileCommand { get; }
    }

    
}
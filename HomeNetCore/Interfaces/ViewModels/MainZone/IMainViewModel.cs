using System.ComponentModel;

namespace HomeNetCore.Interfaces.ViewModels.MainZone
{
    public interface IMainViewModel : INotifyPropertyChanged
    {
       
        // Системные приказы для MainWindow.xaml.cs
        record CloseRequest;

        record ToggleSize;

        record MinimizeRequest;


    }
}

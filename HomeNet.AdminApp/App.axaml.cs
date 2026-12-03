using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HomeNet.AdminApp.Controls.Main;
using HomeNet.AdminApp.DI;
using HomeNetOrm.Helpers;

namespace HomeNet.AdminApp
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        { 
            var dbPath = DatabasePathHelper.GetDatabasePath("admin_cache.db");
            AdminCompositionRoot.Initialize("http://localhost:5000", $"Data Source={dbPath}");

            
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }
        
           


            base.OnFrameworkInitializationCompleted();
        }
    }
}
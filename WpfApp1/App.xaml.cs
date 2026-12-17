using System.Windows;
using WpfApp1.Repositories;
using WpfApp1.Views;

namespace WpfApp1;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var view = new MainWindow(new ViewModels.MainViewModel(new Services.CosaService(new CosaRepository())));
        view.Show();
    }
}
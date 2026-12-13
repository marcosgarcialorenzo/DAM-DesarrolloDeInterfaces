using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CatalogoDeVideojuegos.Properties;

namespace CatalogoDeVideojuegos.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly NavigationItem _settingsItem;

    public List<NavigationItem> Vistas { get; }

    [ObservableProperty]
    private NavigationItem _vistaActiva;

    public MainViewModel(bool irASettings = false)
    {
        Vistas =
        [
            new NavigationItem(Resources.Home, "\uE80F", new HomeViewModel()),
            new NavigationItem(Resources.Catalog, "\uE7FC", new CatalogoViewModel())
        ];
        _settingsItem = new NavigationItem(Resources.Settings, "\uE713", new SettingsViewModel());

        _vistaActiva = irASettings ? _settingsItem : Vistas[0];
    }

    [RelayCommand]
    private void IrASettings() => VistaActiva = _settingsItem;

    [RelayCommand]
    private void Salir() => Application.Current.Shutdown();
}
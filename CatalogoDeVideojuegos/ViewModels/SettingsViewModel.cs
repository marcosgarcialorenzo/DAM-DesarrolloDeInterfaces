using System.Globalization;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CatalogoDeVideojuegos.Properties;

namespace CatalogoDeVideojuegos.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    public List<string> Idiomas { get; } = ["Español", "English"];
    public List<string> Temas { get; } = [Resources.ThemeSystem, Resources.ThemeLight, Resources.ThemeDark];

    [ObservableProperty]
    private int _idiomaIndex;

    [ObservableProperty]
    private int _temaIndex;

    public SettingsViewModel()
    {
        // Se asignan los CAMPOS (no las propiedades) para no disparar los métodos On...Changed
        _idiomaIndex = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? 0 : 1;

        var tema = Application.Current.ThemeMode;
        _temaIndex = tema == ThemeMode.Light ? 1 : tema == ThemeMode.Dark ? 2 : 0;
    }

    partial void OnIdiomaIndexChanged(int value)
    {
        var cultura = new CultureInfo(value == 0 ? "es" : "en");
        Thread.CurrentThread.CurrentUICulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;

        // BeginInvoke para no cerrar la ventana en mitad del cambio del ComboBox
        Application.Current.Dispatcher.BeginInvoke(() => App.RecargarVentana(true));
    }

    partial void OnTemaIndexChanged(int value)
    {
        Application.Current.ThemeMode = value switch
        {
            1 => ThemeMode.Light,
            2 => ThemeMode.Dark,
            _ => ThemeMode.System
        };
    }
}
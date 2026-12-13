using System.Windows;

namespace CatalogoDeVideojuegos;

public partial class App : Application
{
    // Los textos de x:Static no se actualizan solos, así que
    // para cambiar de idioma se crea una ventana nueva y se cierra la vieja.
    public static void RecargarVentana(bool irASettings)
    {
        var vieja = Current.MainWindow;
        var nueva = new MainWindow(irASettings);
        Current.MainWindow = nueva;
        nueva.Show();
        vieja.Close();
    }
}
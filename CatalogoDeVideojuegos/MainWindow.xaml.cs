using System.Windows;
using CatalogoDeVideojuegos.ViewModels;

namespace CatalogoDeVideojuegos;

public partial class MainWindow : Window
{
    // Constructor sin parámetros: lo necesita StartupUri
    public MainWindow() : this(false) { }

    public MainWindow(bool irASettings)
    {
        InitializeComponent();
        DataContext = new MainViewModel(irASettings);
    }
}
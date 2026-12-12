using System.Windows;
using ListaDeTareas.ViewModels;
using ListaDeTareas.Repositories;

namespace ListaDeTareas.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new TareasRepository());
    }
}
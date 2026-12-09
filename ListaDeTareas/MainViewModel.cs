namespace ListaDeTareas;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

partial class MainViewModel : ObservableObject
{
    public ObservableCollection<Tarea> Tareas { get; } = new();

    [ObservableProperty] private string _nuevoTitulo = "";

    [RelayCommand]
    private void Anadir()
    {
        if (string.IsNullOrWhiteSpace(_nuevoTitulo))
        {
            return;
        }
        Tareas.Add(new Tarea { Titulo = _nuevoTitulo });
        NuevoTitulo = "";
    }
}
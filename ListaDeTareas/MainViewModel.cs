namespace ListaDeTareas;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

partial class MainViewModel : ObservableObject
{
    public ObservableCollection<Tarea> Tareas { get; } = new();

    [ObservableProperty] private string _nuevoTitulo = "";
    [ObservableProperty] private Tarea? _tareaSeleccionada;

    [RelayCommand]
    private void Anadir()
    {
        if (string.IsNullOrWhiteSpace(NuevoTitulo))
        {
            return;
        }
        Tareas.Add(new Tarea { Titulo = NuevoTitulo });
        NuevoTitulo = "";
    }

    [RelayCommand]
    private void Eliminar()
    {
        if (TareaSeleccionada == null)
        {
            return;
        }

        Tareas.Remove(TareaSeleccionada);
    }
}
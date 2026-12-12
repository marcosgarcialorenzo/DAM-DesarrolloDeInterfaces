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

    [RelayCommand]
    private void AlternarCompletada()
    {
        if (TareaSeleccionada == null)
        {
            return;
        }
        var posicion = Tareas.IndexOf(TareaSeleccionada);
        var nuevaTarea = new Tarea
        {
            Titulo = TareaSeleccionada.Titulo,
            Completada = !TareaSeleccionada.Completada
        };
        Tareas[posicion] = nuevaTarea;
        TareaSeleccionada = nuevaTarea;
    }

    partial void OnTareaSeleccionadaChanged(Tarea? value)
    {
        // TU TURNO
        // Si value no es null → NuevoTitulo = el título de esa tarea
        // Si es null          → NuevoTitulo = ""
        if (value != null)
        {
            NuevoTitulo = value.Titulo;
        }
        else
        {
            NuevoTitulo = "";
        }
    }

    [RelayCommand]
    private void Modificar()
    {
        if (TareaSeleccionada == null || string.IsNullOrWhiteSpace(NuevoTitulo))
        {
            return;
        }
        var posicion = Tareas.IndexOf(TareaSeleccionada);
        var nuevaTarea = new Tarea
        {
            Titulo = NuevoTitulo,
            Completada = TareaSeleccionada.Completada
        };
        Tareas[posicion] = nuevaTarea;
        TareaSeleccionada = nuevaTarea;
    }
}
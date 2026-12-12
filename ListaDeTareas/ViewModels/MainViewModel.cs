namespace ListaDeTareas.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ListaDeTareas.Models;
using ListaDeTareas.Repositories;

partial class MainViewModel : ObservableObject
{
    private readonly ITareasRepository _repositorio;

    public ObservableCollection<Tarea> Tareas { get; }

    public MainViewModel(ITareasRepository repositorio)
    {
        _repositorio = repositorio;
        Tareas = new ObservableCollection<Tarea>(_repositorio.ObtenerTareas());
    }

    [ObservableProperty] private string _nuevoTitulo = "";
    [ObservableProperty] private Tarea? _tareaSeleccionada;

    [RelayCommand]
    private void Anadir()
    {
        if (string.IsNullOrWhiteSpace(NuevoTitulo))
        {
            return;
        }
        var tarea = new Tarea { Titulo = NuevoTitulo };   // 1) la guardo en una variable
        _repositorio.GuardarTarea(tarea);                 // 2) al repositorio
        Tareas.Add(tarea);                                // 3) a la lista de la pantalla
        NuevoTitulo = "";
    }

    [RelayCommand]
    private void Eliminar()
    {
        if (TareaSeleccionada == null)
        {
            return;
        }
        _repositorio.EliminarTarea(TareaSeleccionada);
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
        _repositorio.ActualizarTarea(TareaSeleccionada, nuevaTarea);
        Tareas[posicion] = nuevaTarea;
        TareaSeleccionada = nuevaTarea;
    }

    partial void OnTareaSeleccionadaChanged(Tarea? value)
    {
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
        _repositorio.ActualizarTarea(TareaSeleccionada, nuevaTarea);
        Tareas[posicion] = nuevaTarea;
        TareaSeleccionada = nuevaTarea;
    }
}
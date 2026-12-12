namespace ListaDeTareas.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ListaDeTareas.Models;
using ListaDeTareas.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

partial class MainViewModel : ObservableObject
{
    private readonly ITareasRepository _repositorio;

    public ObservableCollection<Tarea> Tareas { get; }

    public ICollectionView TareasAgrupadas { get; }

    public MainViewModel(ITareasRepository repositorio)
    {
        _repositorio = repositorio;
        Tareas = new ObservableCollection<Tarea>(_repositorio.ObtenerTareas());

        TareasAgrupadas = CollectionViewSource.GetDefaultView(Tareas);
        // El agrupado ignora mayúsculas: "casa" y "Casa" van al mismo grupo
        TareasAgrupadas.GroupDescriptions.Add(
            new PropertyGroupDescription(nameof(Tarea.Categoria), null, StringComparison.OrdinalIgnoreCase));
        TareasAgrupadas.SortDescriptions.Add(
            new SortDescription(nameof(Tarea.Categoria), ListSortDirection.Ascending));
    }

    [ObservableProperty] private string _nuevoTitulo = "";
    [ObservableProperty] private string _nuevaCategoria = "";
    [ObservableProperty] private Tarea? _tareaSeleccionada;

    // Si no se escribe nada, la categoría es "General"
    private string CategoriaNormalizada =>
        string.IsNullOrWhiteSpace(NuevaCategoria) ? "General" : NuevaCategoria.Trim();

    [RelayCommand]
    private void Anadir()
    {
        if (string.IsNullOrWhiteSpace(NuevoTitulo))
        {
            return;
        }
        var tarea = new Tarea { Titulo = NuevoTitulo, Categoria = CategoriaNormalizada };
        _repositorio.GuardarTarea(tarea);
        Tareas.Add(tarea);
        NuevoTitulo = "";
        NuevaCategoria = "";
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
            Completada = !TareaSeleccionada.Completada,
            Categoria = TareaSeleccionada.Categoria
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
            NuevaCategoria = value.Categoria;
        }
        else
        {
            NuevoTitulo = "";
            NuevaCategoria = "";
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
            Completada = TareaSeleccionada.Completada,
            Categoria = CategoriaNormalizada
        };
        _repositorio.ActualizarTarea(TareaSeleccionada, nuevaTarea);
        Tareas[posicion] = nuevaTarea;
        TareaSeleccionada = nuevaTarea;
    }
}
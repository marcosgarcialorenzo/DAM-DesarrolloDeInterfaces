namespace ListaDeTareas.Repositories;

using ListaDeTareas.Models;

class TareasRepository : ITareasRepository
{
    private readonly List<Tarea> _tareas = new();

    void ITareasRepository.GuardarTarea(Tarea tarea)
    {
        _tareas.Add(tarea);
    }

    void ITareasRepository.EliminarTarea(Tarea tarea)
    {
        _tareas.Remove(tarea);
    }

    void ITareasRepository.ActualizarTarea(Tarea tarea, Tarea tareaActualizada)
    {
        var posicion = _tareas.IndexOf(tarea);
        if (posicion >= 0)
        {
            _tareas[posicion] = tareaActualizada;
        }
    }

    IEnumerable<Tarea> ITareasRepository.ObtenerTareas()
    {
        return new List<Tarea>(_tareas);
    }
}
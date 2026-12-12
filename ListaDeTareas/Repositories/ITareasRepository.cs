namespace ListaDeTareas.Repositories;

using ListaDeTareas.Models;

interface ITareasRepository
{
    void GuardarTarea(Tarea tarea);
    void EliminarTarea(Tarea tarea);
    void ActualizarTarea(Tarea tarea, Tarea tareaActualizada);
    IEnumerable<Tarea> ObtenerTareas();
}
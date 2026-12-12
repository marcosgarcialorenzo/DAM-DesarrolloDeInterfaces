namespace ListaDeTareas.Models;

class Tarea
{
    public string Titulo { get; set; } = "";
    public bool Completada { get; set; }
    public string Categoria { get; set; } = "General";

    public override string ToString()
    {
        return Completada ? $"[X] {Titulo}" : $"[ ] {Titulo}";
    }
}
namespace ListaDeTareas;

class Tarea
{
    public string Titulo { get; set; } = "";
    public bool Completada { get; set; }

    public override string ToString()
    {
        // Devuelve un texto como:  [ ] Comprar pan   o   [X] Comprar pan
        // TU TURNO: usa Completada para elegir entre "[ ]" y "[X]"
        // pista: el operador ternario   condicion ? valorSiTrue : valorSiFalse
        return Completada ? $"[X] {Titulo}" : $"[ ] {Titulo}";
    }
}
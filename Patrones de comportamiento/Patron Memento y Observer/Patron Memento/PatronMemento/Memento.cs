namespace PatronMemento
{
    // Clase para el Memento
    public class Memento
    {
        // Propiedad para almacenar el estado interno del objeto
        public string? State { get; set; } // Almacena el estado interno, solo lectura

        // Constructor que inicializa el estado al crearlo
        public Memento(string? state) => State = state; // Inicializa el estado al crearlo
    }
}
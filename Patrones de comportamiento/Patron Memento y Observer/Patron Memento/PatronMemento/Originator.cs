namespace PatronMemento
{
    // Clase que administra el estado y crea y almacena Mementos
    public class Originator
    {
        public string? State { get; set; } // Estado actual del objeto

        // Crear un Memento con el estado actual
        public Memento CrearMemento() => new Memento(State);

        // Restaura el estado desde un Memento
        public void RestaurarMemento(Memento memento) => State = memento.State;
    }
}
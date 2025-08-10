namespace PatronMemento
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inicializa el estado del Originator
            Originator _originator = new Originator{State = "State1"};
            Caretaker _caretaker = new Caretaker();

            // Muestra el estado del Originator
            Console.WriteLine("Estado Inicial: " + _originator.State);

            // Guarda el estado actual en el Caretaker
            _caretaker.Memento = _originator.CrearMemento();

            // Cambia el estado del Originator
            _originator.State = "State2";

            // Muestra el nuevo estado del Originator
            Console.WriteLine("Nuevo Estado: " + _originator.State);
            
            // Restaura el estado anterior del Originator
            _originator.RestaurarMemento(_caretaker.Memento);

            // Muestra el estado restaurado del Originator
            Console.WriteLine("Estado Restaurado: " + _originator.State);

            Console.ReadKey();

        }
    }
}
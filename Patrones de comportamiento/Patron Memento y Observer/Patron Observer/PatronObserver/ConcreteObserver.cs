namespace PatronObserver
{
    // Clase para definir un observador
    public class ConcreteObserver : IObserver
    {
        private string _name; // Nombre del observador, usado para identificarle

        public ConcreteObserver(string name) => _name = name;

        public void Update(string? state) => Console.WriteLine($"{_name} actualización recibida: {state}");
    }
}
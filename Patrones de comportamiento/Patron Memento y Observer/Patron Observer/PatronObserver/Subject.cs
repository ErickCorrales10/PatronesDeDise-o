namespace PatronObserver
{
    // Clase para el sujeto a observar
    public class Subject
    {
        // Campo de la clases para almacenar en una lista a los observadores
        private List<IObserver> _observers = new List<IObserver>();

        // Campo para almacenar el estado actual del sujeto
        public string? State { get; private set; }

        // Método para registrar un observador al sujeto
        public void Attach(IObserver observer) => _observers.Add(observer);

        // Método para desvincular un observador del sujeto
        public void Detach(IObserver observer) => _observers.Remove(observer);

        // Método para notificar a todos los observadores cuando el estado del sujeto cambia
        public void NotifyObservers() => _observers.ForEach(observer => observer.Update(State));

        // Método para cambiar el estado del sujeto
        public void ChangeState(string state)
        {
            State = state;
            NotifyObservers();
        }

    }
}
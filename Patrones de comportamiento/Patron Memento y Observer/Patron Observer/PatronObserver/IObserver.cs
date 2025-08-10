namespace PatronObserver
{
    // Interfaz que define el método que debe implementar cada observador
    public interface IObserver
    {
        void Update(string? state); // Método que se ejecuta cuando se cambia el estado del Observable
    }
}
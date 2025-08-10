namespace PatronChainAndCommand
{
    // Interfaz para los comandos del juego
    public interface ICommand
    {
        void Execute(int puntos); // Método que debe ser implementado por los comandos concretos
    }
}
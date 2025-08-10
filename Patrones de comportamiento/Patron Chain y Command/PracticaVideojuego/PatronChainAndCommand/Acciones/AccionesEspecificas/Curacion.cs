namespace PatronChainAndCommand
{
    // Clase para aplicar la lógica de la curación en el programa
    public class Curacion : ICommand
    {
        // Campos privados para la lógica de la clase
        private readonly string _nombreJugador;
        private readonly string _objetivo;
        private Jugador? _jugador; // Referencia a la clase Jugador

        // Constructor que recibe el objetivo y la referencia al jugador
        public Curacion(string nombreJugador, string objetivo, Jugador jugador)
        {
            _nombreJugador = nombreJugador;
            _objetivo = objetivo;
            _jugador = jugador;
        }

        // Método para ejecutar la curación al objetivo con los puntos proporcionados
        public void Execute(int puntosCuracion)
        {
            if (_jugador != null)
                _jugador.Curar(_nombreJugador, _objetivo, puntosCuracion);
        }

    }
}
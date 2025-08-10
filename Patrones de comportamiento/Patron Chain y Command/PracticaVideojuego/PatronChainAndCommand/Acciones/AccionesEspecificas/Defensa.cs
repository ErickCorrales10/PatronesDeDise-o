namespace PatronChainAndCommand
{
    // Clase para aplicar la lógica de la defensa en el programa
    public class Defensa : ICommand
    {
        // Campos privados para la lógica de la clase
        private readonly string _nombreJugador;
        private readonly string _objetivo;
        private Jugador? _jugador; // Referencia a la clase Jugador


        // Constructor que recibe el objetivo y la referencia al jugador
        public Defensa(string nombreJugador, string objetivo, Jugador jugador)
        {
            _nombreJugador = nombreJugador;
            _objetivo = objetivo;
            _jugador = jugador;
        }

        // Método para ejecutar la defensa al objetivo con los puntos proporcionados
        public void Execute(int puntosDefensa)
        {
            if (_jugador != null)
                _jugador.Defender(_nombreJugador, _objetivo, puntosDefensa);
        }
        
    }
}

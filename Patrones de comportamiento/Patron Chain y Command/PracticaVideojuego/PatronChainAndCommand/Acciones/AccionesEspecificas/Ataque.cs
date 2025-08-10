namespace PatronChainAndCommand
{
    // Clase para aplicar la lógica del ataque en el programa
    public class Ataque : ICommand
    {
        // Campos privados para la lógica de la clase
        private readonly string _nombreJugador;
        private readonly string _objetivo;
        private Jugador _jugador; // Referencia a la clase Jugador

        // Constructor que recibe el objetivo y la referencia al jugador
        public Ataque(string nombreJugador, string objetivo, Jugador jugador)
        {
            _nombreJugador = nombreJugador;
            _objetivo = objetivo;
            _jugador = jugador;
        }

        // Método para ejecutar el ataque al objetivo con los puntos proporcionados
        public void Execute(int puntosAtaque)
        {
            if (_jugador != null)
                _jugador.Atacar(_nombreJugador, _objetivo, puntosAtaque);
        }
    }
}

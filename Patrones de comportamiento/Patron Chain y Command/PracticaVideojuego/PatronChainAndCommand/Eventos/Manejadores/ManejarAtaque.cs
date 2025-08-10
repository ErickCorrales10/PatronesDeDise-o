namespace PatronChainAndCommand
{
    public class ManejarAtaque : Evento
    {
        // Clase para manejar el evento de ataque del personaje

        // Campos privados para la lógica de la clase
        private readonly int _puntosAtaqueMinimos = 101;
        private readonly int _puntosAtaqueMaximos = 150;
        private readonly ICommand _command; // Referencia a la interfaz para el comando

        // Constructor que recibe el comando para inicializar la clase
        public ManejarAtaque(ICommand command) => _command = command;

        // Método para procesar el evento de curación
        public override void Procesar(int puntosAtaque)
        {
            // Valida que el evento pueda manejar la cantidad de puntos pasados como argumento
            if (puntosAtaque >= _puntosAtaqueMinimos && puntosAtaque <= _puntosAtaqueMaximos)
                _command.Execute(puntosAtaque);
            else
            {
                Console.WriteLine($"\t\tNo se pudo procesar {puntosAtaque} puntos para el ataque. Pasando al siguiente evento\n");
                Console.WriteLine($"\t\tNo hay más eventos para manejar {puntosAtaque}\n");
            }
        }
        
    }
}
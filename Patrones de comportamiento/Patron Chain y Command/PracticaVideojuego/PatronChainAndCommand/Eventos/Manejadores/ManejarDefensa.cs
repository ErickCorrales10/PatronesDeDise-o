namespace PatronChainAndCommand
{
    // Clase para manejar el evento de defenca del personaje
    public class ManejarDefensa : Evento
    {
        // Campos privados para la lógica de la clase
        private readonly int _puntosDefensaMinimos = 51;
        private readonly int _puntosDefensaMaximos = 100;
        private readonly ICommand _command; // Referencia a la interfaz para el comando

        // Constructor que recibe el comando para inicializar la clase
        public ManejarDefensa(ICommand command) => _command = command;

        // Método para procesar el evento de curación
        public override void Procesar(int puntosDefensa)
        {
            // Valida que el evento pueda manejar la cantidad de puntos pasados como argumento
            if (puntosDefensa >= _puntosDefensaMinimos && puntosDefensa <= _puntosDefensaMaximos)
                _command.Execute(puntosDefensa);
            else
            {
                Console.WriteLine($"\t\tNo se pudo procesar {puntosDefensa} puntos para la defensa. Pasando al siguiente evento\n");
                siguienteEvento?.Procesar(puntosDefensa);
            }
        }
        
    }
}
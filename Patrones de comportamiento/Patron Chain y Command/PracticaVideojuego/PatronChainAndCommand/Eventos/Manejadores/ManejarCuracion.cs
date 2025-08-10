namespace PatronChainAndCommand
{
    // Clase para manejar el evento de curación del personaje
    public class ManejarCuracion : Evento
    {
        // Campos privados para la lógica de la clase
        private readonly int _puntosCuracionMinimos = 1;
        private readonly int _puntosCuracionMaximos = 50;
        private readonly ICommand _command; // Referencia a la interfaz para el comando

        // Constructor que recibe el comando para inicializar la clase
        public ManejarCuracion(ICommand command) => _command = command;

        // Método para procesar el evento de curación
        public override void Procesar(int puntosCuracion)
        {
            // Valida que el evento pueda manejar la cantidad de puntos pasados como argumento
            if (puntosCuracion >= _puntosCuracionMinimos && puntosCuracion <= _puntosCuracionMaximos)
                _command.Execute(puntosCuracion);
            else
            {
                Console.WriteLine($"\t\tNo se pudo procesar {puntosCuracion} puntos para la curación. Pasando al siguiente evento\n");
                siguienteEvento?.Procesar(puntosCuracion);
            }
        }
        
    }
}
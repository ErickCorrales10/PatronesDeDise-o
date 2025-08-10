namespace PatronStateStrategy
{
    // Clase para procesar el pago
    public class ProcesandoPago : IEstadoPago
    {
        // Implementación del método para mandar un mensaje del estado del pago
        public void Estado(EstadoPago estado)
        {
            Console.WriteLine("El pago está siendo procesando...");
            Console.ReadKey();

            bool isSuccess = new Random().Next(0, 2) == 1; // Simular que el pago fue aceptado o rechazado

            // Condicional para decidir que hacer dependiendo del estado del pago
            if (isSuccess)
                estado.SiguienteEstado(new PagoCompletado());
            else 
                estado.SiguienteEstado(new PagoFallido());
        }
    }
}
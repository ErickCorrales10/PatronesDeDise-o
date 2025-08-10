namespace PatronStateStrategy
{
    // Clase para el estado del pago fallido
    public class PagoFallido : IEstadoPago
    {
        // Implementación del método para mandar un mensaje del estado del pago
        public void Estado(EstadoPago estado)
        {
            Console.WriteLine("\tError: El pago ha fallado. Intente nuevamente.");
            estado.pago = false;
        }
    }
}
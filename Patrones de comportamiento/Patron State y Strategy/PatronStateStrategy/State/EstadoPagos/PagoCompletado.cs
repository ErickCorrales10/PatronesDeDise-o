namespace PatronStateStrategy
{
    // Clase para el estado del pago completado exitosamente
    public class PagoCompletado : IEstadoPago
    {
        // Implementación del método para mandar un mensaje del estado del pago
        public void Estado(EstadoPago estado)
        {
            Console.WriteLine("El pago se completó exitosamente!");
            estado.pago = true;
        }
    }
}
namespace PatronStateStrategy
{
    public class PagoPendiente : IEstadoPago
    {
        // Implementación del método para mandar un mensaje del estado del pago
        public void Estado(EstadoPago estado)
        {
            Console.WriteLine("El pago está pendiente...");
            Console.ReadKey();
            estado.SiguienteEstado(new ProcesandoPago());
        }
    }
}
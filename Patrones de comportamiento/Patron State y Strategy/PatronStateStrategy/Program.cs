namespace PatronStateStrategy
{
    class Program
    {
        static void Main(string[] args)
        {
            var pasarela = new PasarelaPagos();

            // Pago con Tarjeta de Crédito
            Console.Clear();
            Console.WriteLine("\n\n\t\t\tPagando con Tarjeta de Crédito...\n");
            pasarela.EstablecerMetodoPago(new TarjetaCredito()); // Establecer el método de pago
            EstadoPago estado = new EstadoPago(); // Iniciar el estado del pago
            estado.ProcesarPago(); // Procesar el estado del pago

            //  Validar el estado final del pago
            if (estado.pago)
                Console.WriteLine(pasarela.Procesar(100.50m)); // Procesar el pago de manera exitosa

            Console.ReadKey();

            // Pago con PayPal...
            Console.Clear();
            Console.WriteLine("\n\n\t\t\tPagando con PayPal...\n");
            pasarela.EstablecerMetodoPago(new PayPal()); // Establecer el método de pago
            estado.EstablecerEstado(new PagoPendiente()); // Iniciar el estado del pago
            estado.ProcesarPago(); // Procesar el estado del pago

            //  Validar el estado final del pago    
            if (estado.pago)
                Console.WriteLine(pasarela.Procesar(150.75m)); // Procesar el pago de manera exitosa
    
            Console.ReadKey();

            // Pago con Tranferencia Bancaria...
            Console.Clear();
            Console.WriteLine("\n\n\t\t\tPagando con Transferencia Bancaria...\n");
            pasarela.EstablecerMetodoPago(new Transferencia()); // Establecer el método de pago
            estado.EstablecerEstado(new PagoPendiente()); // Iniciar el estado del pago
            estado.ProcesarPago(); // Procesar el estado del pago

            //  Validar el estado final del pago
            if (estado.pago)
                Console.WriteLine(pasarela.Procesar(200.00m)); // Procesar el pago de manera exitosa
            
            Console.ReadKey();
        }
    }
}
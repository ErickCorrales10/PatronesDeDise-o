namespace PatronStateStrategy
{
    // Clase para el método de pago por Tarjeta de Crédito
    public class TarjetaCredito : IMetodoPago
    {
        // Implementación del método para procesar el pago
        public string ProcesarPago(decimal cantidad) => 
            $"\tPago de ${cantidad} realizado con Tarjeta de Crédito";
    }
}
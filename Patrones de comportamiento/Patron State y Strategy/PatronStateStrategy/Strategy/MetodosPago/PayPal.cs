namespace PatronStateStrategy
{
    // Clase para el método de pago por PayPal
    public class PayPal : IMetodoPago
    {
        // Implementación del método para procesar el pago
        public string ProcesarPago(decimal cantidad) => 
            $"\tPago de ${cantidad} realizado con PayPal";
    }
}
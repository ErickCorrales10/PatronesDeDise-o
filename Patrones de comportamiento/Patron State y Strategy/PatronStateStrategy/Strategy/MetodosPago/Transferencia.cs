namespace PatronStateStrategy
{
    // Clase para el método de pago por transferencia
    public class Transferencia : IMetodoPago
    {
        // Implementación del método para procesar el pago
        public string ProcesarPago(decimal cantidad) => 
            $"\tPago de ${cantidad} realizado con Tranferencia Bancaria";
    }
}
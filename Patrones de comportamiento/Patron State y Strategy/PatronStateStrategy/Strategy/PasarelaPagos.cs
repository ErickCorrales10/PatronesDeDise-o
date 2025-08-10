namespace PatronStateStrategy
{
    // Clase para establecer el método de pago
    public class PasarelaPagos
    {
        // Campos de la clase
        private IMetodoPago? _metodoPago; // Referencia al método de pago

        // Establecer el método de pago
        public void EstablecerMetodoPago(IMetodoPago metodoPago) => _metodoPago = metodoPago;

        // Procesar el método de pago
        public string Procesar(decimal cantidad) => 
            (_metodoPago != null) ? _metodoPago.ProcesarPago(cantidad) : "El método de pago es nulo";
    }
}
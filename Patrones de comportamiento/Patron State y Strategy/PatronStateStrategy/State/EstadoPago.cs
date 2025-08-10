namespace PatronStateStrategy
{
    // Clase para el estadod del pago
    public class EstadoPago
    {
        // Campos de la clase
        private IEstadoPago _estado; // Referencia al estado del pago
        public bool pago = false; // Variable booleana para el estado del pago

        // Constructor para inicializar el estado del pago
        public EstadoPago() => _estado = new PagoPendiente();
        
        // Método para establecer el estado del pago 
        public void EstablecerEstado(IEstadoPago estado) => 
            _estado = estado;

        // Método para procesar el pago según el estado actual del pago
        public void ProcesarPago() => _estado.Estado(this);

        // Método para cambiar al estado siguiente del pago
        public void SiguienteEstado(IEstadoPago estado)
        {
            EstablecerEstado(estado);
            ProcesarPago();
        }
    }
}
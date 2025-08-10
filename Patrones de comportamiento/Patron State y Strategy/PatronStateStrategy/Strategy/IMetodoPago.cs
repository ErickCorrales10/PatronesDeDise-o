namespace PatronStateStrategy
{
    // Interfaz para el método de pago
    public interface IMetodoPago
    {
        string ProcesarPago(decimal cantidad);
    }
}
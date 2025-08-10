namespace PatronBridge
{
    class RepartidorAmazon : Amazon
    {
        private string _numeroPedido;

        public RepartidorAmazon (string idPedido) : base (new EnvioMexico()) =>_numeroPedido = idPedido;

        public RepartidorAmazon(string idPedido, InterfaceEnvio envio) : base (envio) => _numeroPedido = idPedido;

        public string idPedido() => $"Su número de pedido en Amazon fue registrado: #{_numeroPedido}";

    }
}
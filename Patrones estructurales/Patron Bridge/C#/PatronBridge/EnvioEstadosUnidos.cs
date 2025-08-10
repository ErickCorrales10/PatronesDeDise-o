namespace PatronBridge
{
    class EnvioEstadosUnidos : InterfaceEnvio
    {
        public string ProcesarPedido() => "Pedido procesado a Estados Unidos";

        public string Enviar() => "Pedido enviado a Estados Unidos";

        public string Entregar() => "Pedido entregado en Estados Unidos";
    }
}
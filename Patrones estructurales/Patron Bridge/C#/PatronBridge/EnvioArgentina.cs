namespace PatronBridge
{
    class EnvioArgentina : InterfaceEnvio
    {
        public string ProcesarPedido() => "Pedido procesado a Argentina";

        public string Enviar() => "Pedido enviado a Argentina";

        public string Entregar() => "Pedido entregado en Argentina";
    }
}
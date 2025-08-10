namespace PatronBridge
{
    class EnvioMexico : InterfaceEnvio
    {
        public string ProcesarPedido() => "Pedido procesado a México";

        public string Enviar() => "Pedido enviado a México";

        public string Entregar() => "Pedido entregado en México";
    }
}
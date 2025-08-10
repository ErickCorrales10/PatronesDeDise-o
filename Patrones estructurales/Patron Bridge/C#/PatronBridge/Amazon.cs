
namespace PatronBridge
{
    public abstract class Amazon
    {
        protected InterfaceEnvio interfaceEnvio;

        public Amazon(InterfaceEnvio envio) => interfaceEnvio = envio;

        public string ProcesarPedido() => interfaceEnvio.ProcesarPedido();

        public string EnviarPaquete() => interfaceEnvio.Enviar();

        public string EntregarPaquete() => interfaceEnvio.Entregar();

        public void AsignarEnvio(InterfaceEnvio envio) => interfaceEnvio = envio;

        public InterfaceEnvio ObtenerEnvio() => interfaceEnvio;
        
    }
}
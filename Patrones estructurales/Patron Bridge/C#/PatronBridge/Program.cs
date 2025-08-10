
namespace PatronBridge
{
    class Program
    {
        static void Main(string[] args)
        {
            RepartidorAmazon repartidor =  new RepartidorAmazon("55667");

            Console.WriteLine(repartidor.ProcesarPedido());
            Console.WriteLine(repartidor.EnviarPaquete());
            Console.WriteLine(repartidor.EntregarPaquete());
            Console.ReadKey();

            repartidor.AsignarEnvio(new EnvioEstadosUnidos());
            Console.WriteLine(repartidor.ProcesarPedido()); 
            Console.WriteLine(repartidor.EnviarPaquete());
            Console.WriteLine(repartidor.EntregarPaquete()); 
            Console.ReadKey();
        }
    }
}
namespace PatronChain
{
    public class Presidente : Aprobador
    {
        public override void ProcesarSolicitud(int monto) => 
            Console.WriteLine($"Presidente aprobó la solicitud de {monto} dólares");
    }
}

namespace PatronChain
{
    public class Gerente : Aprobador
    {
        public override void ProcesarSolicitud(int monto) 
        {
            if (monto <= 1000)
                Console.WriteLine($"Gerente aprobó la solicitud de {monto} dólares");
            else if (_sucesor != null)
                _sucesor.ProcesarSolicitud(monto);
        }
    }
}

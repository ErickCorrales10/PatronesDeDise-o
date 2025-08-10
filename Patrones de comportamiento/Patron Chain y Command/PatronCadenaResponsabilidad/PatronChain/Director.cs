namespace PatronChain
{
    public class Director : Aprobador
    {
        public override void ProcesarSolicitud(int monto) 
        {
            if (monto <= 5000)
                Console.WriteLine($"Director aprobó la solicitud de {monto} dólares");
            else if (_sucesor != null)
                _sucesor.ProcesarSolicitud(monto);
        }
    }
}

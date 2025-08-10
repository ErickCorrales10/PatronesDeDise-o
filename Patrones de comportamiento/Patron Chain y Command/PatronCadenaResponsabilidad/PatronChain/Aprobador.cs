namespace PatronChain
{
    public abstract class Aprobador
    {
        protected Aprobador? _sucesor;

        public void EstablecerSucesor(Aprobador sucesor) => _sucesor = sucesor;

        public abstract void ProcesarSolicitud(int monto);
    }
}
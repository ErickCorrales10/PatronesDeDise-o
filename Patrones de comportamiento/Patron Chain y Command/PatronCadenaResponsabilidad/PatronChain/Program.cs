namespace PatronChain
{
    class Program 
    {
        static void Main(string[] args)
        {
            // Crear la cadena de responsabilidad
            Aprobador gerente = new Gerente();
            Aprobador director = new Director();
            Aprobador presidente = new Presidente();

            // Establecer sucesores
            gerente.EstablecerSucesor(director);
            director.EstablecerSucesor(presidente);

            // Probar la cadena con diferentes montos
            gerente.ProcesarSolicitud(500); // Gerente aprueba
            gerente.ProcesarSolicitud(3000); // Director aprueba
            gerente.ProcesarSolicitud(10000); // Presidente aprueba
        }
    }
}

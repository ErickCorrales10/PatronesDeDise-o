namespace PatronChainAndCommand
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables para el nombre del jugador y el jugador en sí mismo
            string? _nombreJugador;
            string? _nombreObjetivo;
            Jugador _jugador =  new Jugador();

            // Ingresar el nombre de jugador
            Console.Write("Ingrese el nombre del jugador: ");
            _nombreJugador = Console.ReadLine();
            Console.Write("Ingrese el nombre del objetivo: ");
            _nombreObjetivo = Console.ReadLine();
            Console.Clear();
            
            Console.WriteLine($"\t\tBienvenido/a {_nombreJugador}!. Vamos a comenzar a jugar\n");
            Console.ReadKey();
            Console.Clear();

            // Creando los comandos
            ICommand curacion = new Curacion(_nombreJugador, _nombreObjetivo, _jugador);
            ICommand defensa = new Defensa(_nombreJugador, _nombreObjetivo, _jugador);
            ICommand ataque = new Ataque(_nombreJugador, _nombreObjetivo, _jugador);

            // Creando los eventos
            Evento eventoCuracion = new ManejarCuracion(curacion);
            Evento eventoDefensa = new ManejarDefensa(defensa);
            Evento eventoAtaque = new ManejarAtaque(ataque);

            // Cadena de eventos
            eventoCuracion.EstablecerSiguiente(eventoDefensa);
            eventoDefensa.EstablecerSiguiente(eventoAtaque);

            // Puntos para los eventos
            Console.WriteLine("*************** Procesando la cantidad de 20 puntos ******************\n");
            eventoCuracion.Procesar(20);
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("*************** Procesando la cantidad de 70 puntos ******************\n");
            eventoCuracion.Procesar(70);
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("*************** Procesando la cantidad de 120 puntos *****************\n");
            eventoCuracion.Procesar(120);
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("*************** Procesando la cantidad de 200 puntos *****************\n");
            eventoCuracion.Procesar(200);
            Console.ReadKey();
            Console.Clear();
        }
    }
}
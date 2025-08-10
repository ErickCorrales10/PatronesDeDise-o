using System.ComponentModel.Design;

namespace PatronDecorator
{
    class Program
    {
        public static void Main(string[] args)
        {
            // Creación de personajes
            Personaje ninja = new Ninja();
            Personaje samurai = new Samurai();
            Personaje pirata = new Pirata();
            Personaje demonio = new Demonio();
            Personaje mago = new Mago();

            int ban;

            // Bucle para mostrar el menú y manejar las selecciones del usuario
            do
            {
                ban = 0; // Inicializa la bandera para controlar la salida del bucle

                switch (Menu()) // Llama al método Menu para obtener la opción del usuario
                {
                    case '1': 
                        Console.Clear();
                        Console.WriteLine("\n\n\t\tPersonajes con decoradores base\n");

                        ninja.Descripcion();
                        samurai.Descripcion();
                        pirata.Descripcion();
                        demonio.Descripcion();
                        mago.Descripcion();

                        Console.ReadKey();
                        break;

                    case '2': 
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n\n\t\tTerreno Nevado\n");
                        
                        // Agregar decorador para terrenos nevados
                        ninja = new ZonaNevada(ninja);
                        samurai = new ZonaNevada(samurai);
                        pirata = new ZonaNevada(pirata);
                        demonio = new ZonaNevada(demonio);
                        mago = new ZonaNevada(mago);

                        // Mostrar los decoradores agregados
                        ninja.Descripcion();
                        samurai.Descripcion();
                        pirata.Descripcion();
                        demonio.Descripcion();
                        mago.Descripcion();

                        Console.ReadKey();
                        break;

                    case '3': 
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("\n\n\t\tDesierto\n");

                        // Agregar decorador para terrenos desérticos
                        ninja = new Desierto(ninja);
                        samurai = new Desierto(samurai);
                        pirata = new Desierto(pirata);
                        demonio = new Desierto(demonio);
                        mago = new Desierto(mago);

                        // Mostrar los decoradores agregados
                        ninja.Descripcion();
                        samurai.Descripcion();
                        pirata.Descripcion();
                        demonio.Descripcion();
                        mago.Descripcion();

                        Console.ReadKey();
                        break;

                    case '4': 
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n\n\t\tMontaña\n");

                        // Agregar decorador para terrenos montañosos
                        ninja = new Montaña(ninja);
                        samurai = new Montaña(samurai);
                        pirata = new Montaña(pirata);
                        demonio = new Montaña(demonio);
                        mago = new Montaña(mago);

                        // Mostrar los decoradores agregados
                        ninja.Descripcion();
                        samurai.Descripcion();
                        pirata.Descripcion();
                        demonio.Descripcion();
                        mago.Descripcion();
                        
                        Console.ReadKey();
                        break;

                    case '5': 
                        Console.Clear(); 
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n\n\t\tIsla\n");

                        // Agregar decorador para islas
                        ninja = new Isla(ninja);
                        samurai = new Isla(samurai);
                        pirata = new Isla(pirata);
                        demonio = new Isla(demonio);
                        mago = new Isla(mago);

                        // Mostrar los decoradores agregados
                        ninja.Descripcion();
                        samurai.Descripcion();
                        pirata.Descripcion();
                        demonio.Descripcion();
                        mago.Descripcion();
                        
                        Console.ReadKey();
                        break;

                    case '6': 
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\n\n\t\tSelva\n");

                        // Agregar decorador para terrenos nevados
                        ninja = new Selva(ninja);
                        samurai = new Selva(samurai);
                        pirata = new Selva(pirata);
                        demonio = new Selva(demonio);
                        mago = new Selva(mago);

                        // Mostrar los decoradores agregados
                        ninja.Descripcion();
                        samurai.Descripcion();
                        pirata.Descripcion();
                        demonio.Descripcion();
                        mago.Descripcion();
                        
                        Console.ReadKey();
                        break;

                    case '7':
                        Console.Clear();
                        Console.WriteLine("\n\n\t\tHasta luego\n\n");
                        ban = 1;
                        break;
                }

                // Volver a los valores originales
                ninja = new Ninja();
                samurai = new Samurai();
                pirata = new Pirata();
                demonio = new Demonio();
                mago = new Mago();

            } while (ban != 1);

        }

        static char Menu()
        {
            int ban;
            char valor = '0';
            do
            {
                ban = 1;
                Console.Clear();
                Console.WriteLine("\n\n\n\t\t\tMenú\n\n");
                Console.WriteLine("\t\t1) Personajes");
                Console.WriteLine("\t\t2) Personajes en Zona Nevada");
                Console.WriteLine("\t\t3) Personajes en Desierto");
                Console.WriteLine("\t\t4) Personajes en Montaña");
                Console.WriteLine("\t\t5) Personajes en Isla");
                Console.WriteLine("\t\t6) Personajes en Selva");
                Console.WriteLine("\t\t7) Salir");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true);

                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4'
                    && opc.KeyChar != '5'
                    && opc.KeyChar != '6'
                    && opc.KeyChar != '7')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0;
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1);

            return valor;

        }
    }
}
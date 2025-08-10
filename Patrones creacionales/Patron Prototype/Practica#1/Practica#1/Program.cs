using System;
using System.Reflection.Emit;

namespace PatronPrototipoArticulo
{
    public class Program
    {
        // Inicicalizar artículos
        static Articulo enciclopediaPrototipo = new Enciclopedia();
        static Articulo libroPrototipo = new Libro();
        static Articulo periodicoPrototipo = new Periodico();
        static Articulo revistaPrototipo = new Revista();

        static List<Articulo> _listaArticulos = new List<Articulo>();

        public static void Main(string[] args)
        {
            int ban = 1;
            Articulo articulo;

            // Creamos los objetos clonados de los prototipos
            CreacionArticulos();

            // Creamos el objeto para saber que tipo de usuario está accediendo al programa
            Console.Clear();
            Usuario objUsuario = new Usuario();
            objUsuario.IngresarMatricula();

            if(objUsuario.ValidarUsuario())
                do
                {
                    switch (Menu())
                    {
                        case '1':
                            Console.Clear();
                            objUsuario.VerPrestamos();
                            Console.ReadKey();
                            break;
                        case '2':
                            Console.Clear();
                            Console.WriteLine("\n\n\t\tRealizar préstamo");
                            articulo = SeleccionarArticulo(_listaArticulos);
                            objUsuario.AgregarPrestamo(objUsuario, articulo);
                            break;

                        case '3':
                            Console.Clear();
                            Console.WriteLine("\n\n\t\tDevolver artículo");
                            objUsuario.EliminarPrestamo(objUsuario);
                            break;

                        case '4':
                            Console.Clear();
                            Console.WriteLine("Hasta luego");
                            Console.ReadKey();
                            ban = 0;
                            break;
                    }

                }while(ban != 0);
            else
                Console.WriteLine("Hasta luego");

        }

        static void CreacionArticulos()
        {
            // Enciclopedia
            Articulo enciclopediaBritannica = enciclopediaPrototipo.Clone();
            CrearEnciclopedia(enciclopediaBritannica, 1, "Enciclopedia Britannica", 5, "978-3-16-148410-0", "Encyclopedia Britanica, Inc.", "2010");

            Articulo enciclopediaUniversal = enciclopediaPrototipo.Clone();
            CrearEnciclopedia(enciclopediaUniversal, 2, "Enciclopedia Universal Ilustrada Europeo-Americana", 3, "978-8-42-399999-0", "Espasa-Calpe", "1907");

            Articulo enciclopediaSalvat = enciclopediaPrototipo.Clone();
            CrearEnciclopedia(enciclopediaSalvat, 3, "Enciclopedia Salvat De La Fauna", 10, "978-8-43-456789-5", "Salvat Editores", "1990");

            // Libro
            Articulo libroSoledad = libroPrototipo.Clone();
            CrearLibro(libroSoledad, 4, "Cien Años De Soledad", 6, "978-0-30-747472-8", "Harper & Row", "1967");

            Articulo libroDonQuijote = libroPrototipo.Clone();
            CrearLibro(libroDonQuijote, 5, "Don Quijote De La Mancha", 8, "978-8-49-105086-8", "Real Academia Española", "1605");

            Articulo libroSapiens = libroPrototipo.Clone();
            CrearLibro(libroSapiens, 6, "Sapiens: De Animales A Dioses", 9, "978-0-06-231609-7", "Harper", "2014");

            // Revista

            Articulo revistaNational = revistaPrototipo.Clone();
            CrearRevista(revistaNational, 7, "National Geographic", 2);

            Articulo revistaNew = revistaPrototipo.Clone();
            CrearRevista(revistaNew, 8, "The New Yorker", 1);

            Articulo revistaScience = revistaPrototipo.Clone();
            CrearRevista(revistaScience, 9, "Science", 5);

            // Periódico
            Articulo periodicoYork = periodicoPrototipo.Clone();
            CrearPeriodico(periodicoYork, 10, "The New York Times", 10);

            Articulo periodicoPais = periodicoPrototipo.Clone();
            CrearPeriodico(periodicoPais, 11, "El País", 7);

            Articulo periodicoGuardian = periodicoPrototipo.Clone();
            CrearPeriodico(periodicoGuardian, 12, "The Guardian", 15);
            
        }

        static void CrearPeriodico(Articulo nombrePeriodico, int idArticulo, string nombre, int numeroCopias)
        {
            nombrePeriodico.IdArticulo = idArticulo;
            nombrePeriodico.NombreArticulo = nombre;
            nombrePeriodico.NumeroCopias = numeroCopias;
            _listaArticulos.Add(nombrePeriodico); 
        }

        static void CrearRevista(Articulo nombreRevista, int idArticulo, string nombre, int numeroCopias)
        {
            nombreRevista.IdArticulo = idArticulo;
            nombreRevista.NombreArticulo = nombre;
            nombreRevista.NumeroCopias = numeroCopias;
            _listaArticulos.Add(nombreRevista); 
        }

        static void CrearLibro(Articulo nombreLibro, int idArticulo, string nombre, int numeroCopias, string isbn, string editotial, string anioPublicacion)
        {
            nombreLibro.IdArticulo = idArticulo;
            nombreLibro.NombreArticulo = nombre;
            nombreLibro.NumeroCopias = numeroCopias;
            ((Libro)nombreLibro).ISBN = isbn;
            ((Libro)nombreLibro).Editorial = editotial;
            ((Libro)nombreLibro).AnioPublicacion = anioPublicacion;
            _listaArticulos.Add(nombreLibro);
        }

        static void CrearEnciclopedia(Articulo nombreEnciclopedia, int idArticulo, string nombre, int numeroCopias, string isbn, string editorial, string anioPublicacion)
        {
            nombreEnciclopedia.IdArticulo = idArticulo;
            nombreEnciclopedia.NombreArticulo = nombre;
            nombreEnciclopedia.NumeroCopias = numeroCopias;
            ((Enciclopedia)nombreEnciclopedia).ISBN = isbn;
            ((Enciclopedia)nombreEnciclopedia).Editorial = editorial;
            ((Enciclopedia)nombreEnciclopedia).AnioPublicacion = anioPublicacion;
            _listaArticulos.Add(nombreEnciclopedia);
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
                Console.WriteLine("1) Listar artículos prestados");
                Console.WriteLine("2) Realizar un préstamo");
                Console.WriteLine("3) Devolver un artículo prestado");
                Console.WriteLine("4) Salir");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true);

                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4')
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
        
        static Articulo SeleccionarArticulo(List<Articulo> articulos)
        {
            Console.WriteLine("\nSeleccione un artículo para prestar:\n");
            for (int i = 0; i < articulos.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {articulos[i].NombreArticulo} (Copias disponibles: {articulos[i].NumeroCopias})");
            }

            Console.Write("\n\tSeleccione el número de artículo: ");
            int opcion = Convert.ToInt32(Console.ReadLine());

            return articulos[opcion - 1];
        }
    }
}

using Factory_Method;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    // Clase principal que contiene el método Main
    class Program
    {
        // Método principal
        static void Main(string[] args)
        {
            int ban;

            // Bucle para mostrar el menú y manejar las selecciones del usuario
            do
            {
                ban = 0; // Inicializa la bandera para controlar la salida del bucle

                switch (Menu()) // Llama al método Menu para obtener la opción del usuario
                {
                    case '1': // Opción para Cerveza Artesanal
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n\n\t\tCerveza Artesanal\n");
                        BebidaConAlcohol Cerveza = Creadora.CreadoraBebida(Creadora.CERVEZA);
                        Cerveza.LlenarCampos();
                        Cerveza.MostrarInformacion();
                        Cerveza.Servir();
                        Cerveza.Mezclar("limón");
                        Console.ReadKey();
                        break;

                    case '2': // Opción para Vino Tinto
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("\n\n\t\tVino\n");
                        BebidaConAlcohol Vino = Creadora.CreadoraBebida(Creadora.VINO_TINTO);
                        Vino.LlenarCampos();
                        Vino.MostrarInformacion();
                        Vino.Servir();
                        Vino.Mezclar("agua");
                        Console.ReadKey();
                        break;

                    case '3': // Opción para Vodka
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n\n\t\tVodka\n");
                        BebidaConAlcohol Vodka = Creadora.CreadoraBebida(Creadora.VODKA);
                        Vodka.LlenarCampos();
                        Vodka.MostrarInformacion();
                        Vodka.Servir();
                        Vodka.Mezclar("jugo de naranja");
                        Console.ReadKey();
                        break;

                    case '4': // Opción para Whiskey
                        Console.Clear(); 
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n\n\t\tWhiskey\n");
                        BebidaConAlcohol Whiskey = Creadora.CreadoraBebida(Creadora.WHISKEY);
                        Whiskey.LlenarCampos();
                        Whiskey.MostrarInformacion();
                        Whiskey.Servir();
                        Whiskey.Mezclar("vermouth");
                        Console.ReadKey();
                        break;

                    case '5': // Opción para Tequila
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("\n\n\t\tTequila\n");
                        BebidaConAlcohol Tequila = Creadora.CreadoraBebida(Creadora.TEQUILA);
                        Tequila.LlenarCampos();
                        Tequila.MostrarInformacion();
                        Tequila.Servir();
                        Tequila.Mezclar("soda");
                        Console.ReadKey();
                        break;

                    case '6':
                        Console.WriteLine("\n\n\t\tHasta luego\n\n");
                        ban = 1;
                        break;
                }

            } while (ban != 1);
            
        }

        // Método para la creación de un menú
        static char Menu()
        {
            int ban;
            char valor = '0';

            // Bucle para mostrar el menú hasta que se seleccione una opción válida
            do
            {
                ban = 1;
                Console.Clear();
                Console.WriteLine("\n\n\tBienvenido a Bebidas Alcohólicas\n");
                Console.WriteLine("\n\t\tMenú\n");
                Console.WriteLine("\t1) Cerveza Artesanal");
                Console.WriteLine("\t2) Vino Tinto");
                Console.WriteLine("\t3) Vodka");
                Console.WriteLine("\t4) Whiskey");
                Console.WriteLine("\t5) Tequila");
                Console.WriteLine("\t6) Salir");
                Console.WriteLine("\n\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true); // Captura la opción del usuario

                // Verifica que la opción sea válida
                if (opc.KeyChar != '1'
                   && opc.KeyChar != '2'
                   && opc.KeyChar != '3'
                   && opc.KeyChar != '4'
                   && opc.KeyChar != '5'
                   && opc.KeyChar != '6')
                {
                    Console.WriteLine("\n\n\t\tSeleccione una opción válida!!");
                    ban = 0;
                    Console.ReadKey();
                }
                else
                    valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
            
            } while (ban != 1);

            return valor; 

        }
    }
}

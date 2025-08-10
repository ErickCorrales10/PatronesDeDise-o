namespace PatronDecorator // Define el espacio de nombres para la aplicación, indicando que se está utilizando el patrón Decorador.
{
    class Program // Define la clase principal del programa.
    {
        public static void Main(string[] args) // Método principal que se ejecuta al iniciar la aplicación.
        {
            Vuelo vuelo = new VueloBasico(); // Crea una instancia de VueloBasico, que representa un vuelo básico.

            Console.Clear(); // Limpia la consola para una presentación más clara.
            Console.WriteLine("\n\n\t\tDetalles del vuelo\n\n"); // Muestra el encabezado de detalles del vuelo.
            Console.WriteLine($"\t{vuelo.Descripcion()}"); // Imprime la descripción del vuelo.
            Console.WriteLine("\n\t\tPresiona cualquier tecla para continuar...\n\n"); // Instrucción para el usuario.
            Console.ReadKey(); // Espera a que el usuario presione una tecla.

            Console.Clear(); // Limpia la consola nuevamente.

            int ban; // Variable para controlar la ejecución del bucle.

            // Bucle para mostrar el menú y manejar las selecciones del usuario.
            do
            {
                ban = 0; // Inicializa la bandera para controlar la salida del bucle.

                switch (Menu()) // Llama al método Menu para obtener la opción del usuario.
                {
                    case '1': // Opción 1: Agregar comida al vuelo.
                        Console.Clear(); // Limpia la consola.
                        vuelo = new DecoradorComida(vuelo); // Decora el vuelo con el servicio de comida.
                        break;

                    case '2': // Opción 2: Agregar equipaje al vuelo.
                        Console.Clear(); // Limpia la consola.
                        vuelo = new DecoradorEquipaje(vuelo); // Decora el vuelo con el servicio de equipaje.
                        break;

                    case '3': // Opción 3: Seleccionar asientos.
                        Console.Clear(); // Limpia la consola.
                        if (!DecoradorAsiento.asientoSeleccionado) // Verifica si no se ha seleccionado un asiento.
                            vuelo = new DecoradorAsiento(vuelo); // Decora el vuelo con el servicio de asiento.
                        else
                        { 
                            Console.WriteLine("\n\t\tEl asiento ya ha sido seleccionado."); // Mensaje si el asiento ya fue seleccionado.
                            Console.ReadKey(); // Espera a que el usuario presione una tecla.
                        }
                        break;

                    case '4': // Opción 4: Seleccionar preferencia.
                        Console.Clear(); // Limpia la consola.
                        if (!DecoradorPreferencia.preferenciaSeleccionada) // Verifica si no se ha seleccionado una preferencia.
                            vuelo = new DecoradorPreferencia(vuelo); // Decora el vuelo con la preferencia seleccionada.
                        else
                        {
                            Console.WriteLine("\n\t\tLa preferencia ya ha sido seleccionada."); // Mensaje si la preferencia ya fue seleccionada.
                            Console.ReadKey(); // Espera a que el usuario presione una tecla.
                        }
                        break;

                    case '5': // Opción 5: Terminar la compra de vuelo y mostrar la información.
                        Console.Clear(); // Limpia la consola.
                        Console.WriteLine("\n\n\t\tInformación de vuelo\n\n"); // Encabezado para la información del vuelo.
                        Console.WriteLine($"\t{vuelo.Descripcion()}"); // Imprime la descripción del vuelo.
                        Console.WriteLine($"\n\n\t\tCosto del vuelo: ${vuelo.Costo}"); // Muestra el costo del vuelo.
                        Console.ReadKey();
                        ban = 1; // Cambia la bandera para salir del bucle.
                        break;
                }           
        
            } while (ban != 1); // Repite el bucle mientras ban no sea igual a 1.
        }

        static char Menu() // Método que muestra el menú y devuelve la opción seleccionada por el usuario.
        {
            int ban; // Variable para controlar la ejecución del bucle.
            char valor = '0'; // Variable para almacenar la opción seleccionada.
            do
            {
                ban = 1; // Inicializa la bandera para controlar la salida del bucle.
                Console.Clear(); // Limpia la consola.
                Console.WriteLine("\n\n\n\t\t\tProductos y servicios\n\n"); // Muestra el encabezado del menú.
                // Opciones del menú para el usuario:
                Console.WriteLine("\t\t1) Comida");
                Console.WriteLine("\t\t2) Equipaje");
                Console.WriteLine("\t\t3) Asientos");
                Console.WriteLine("\t\t4) Preferencia");
                Console.WriteLine("\t\t5) Terminar compra de vuelo");
                Console.Write("\n\t\tSeleccione una opción: "); // Solicita al usuario que seleccione una opción.
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la opción del usuario.

                // Verifica si la opción seleccionada es válida.
                if (opc.KeyChar != '1' && opc.KeyChar != '2' && opc.KeyChar != '3' && opc.KeyChar != '4' && opc.KeyChar != '5')
                {
                    Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); // Mensaje si la opción no es válida.
                    ban = 0; // Cambia la bandera para continuar el bucle.
                    Console.ReadKey(); // Espera a que el usuario presione una tecla.
                }
                else
                    valor = opc.KeyChar; // Asigna la opción válida al valor a devolver.
                
            } while (ban != 1); // Repite el bucle mientras ban no sea igual a 1.

            return valor; // Devuelve la opción seleccionada por el usuario.
        }
    }
}

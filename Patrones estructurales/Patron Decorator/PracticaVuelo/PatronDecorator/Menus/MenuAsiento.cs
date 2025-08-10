namespace PatronDecorator
{
    // Clase que representa un menú para la selección de asientos en un vuelo
    public class MenuAsiento
    {
        // Método estático que muestra el menú y espera una selección del usuario
        public static string SeleccionMenu()
        {
            switch (Menu()) // Llama al método Menu para obtener la opción del usuario
            {
                case '1': 
                    return "Asiento Económico - $2000";

                case '2': 
                    return "Asiento Premium - $3500";

                case '3': 
                    return "Asiento Clase Ejecutiva - $5000";

                case '4': 
                    return "Asiento Primera Clase - $10000";

                case '5':
                    return "Asiento en Salida de Emergencia - $2400";

                case '6':
                    return "Nada";
            }           

            return ""; // Devuelve una cadena vacía si no se selecciona ninguna opción válida.
        }

        // Método estático que muestra el menú y espera una selección del usuario
        static char Menu()
        {
            int ban; // Variable de control para el bucle
            char valor = '0'; // Variable para almacenar la opción seleccionada
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra el menú de selección de asientos al usuario
                Console.WriteLine("\n\n\n\t\t\tAsiento\n\n");
                Console.WriteLine("\t\t1) Asiento Económico - $2000\n");
                Console.WriteLine("\t\t\t - Espacio básico para piernas y comodidad estándar\n");
                Console.WriteLine("\t\t2) Asiento Premium - $3500\n");
                Console.WriteLine("\t\t\t - Mejor reclinación y comodidad, mayor espacio para piernas\n");
                Console.WriteLine("\t\t3) Asiento Clase Ejecutiva - $5000\n");
                Console.WriteLine("\t\t\t - Espacio y comodidad superiores, con asientos que se convierten en camas\n");
                Console.WriteLine("\t\t4) Asiento Primera Clase - $10000\n");
                Console.WriteLine("\t\t\t - Máximo lujo y comodidad, con asientos completemente planos, servicio a la carta y atención personalizada\n");
                Console.WriteLine("\t\t5) Asiento en Salida de Emergencia - $2400\n");
                Console.WriteLine("\t\t\t - Mayor espacio para piernas\n");
                Console.WriteLine("\t\t6) Regresar");
                Console.Write("\n\t\tSeleccione una opción: "); // Solicita al usuario seleccionar una opción
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la tecla presionada sin mostrarla en la consola

                // Valida que la opción seleccionada sea válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4'
                    && opc.KeyChar != '5'
                    && opc.KeyChar!= '6')
                    {
                        // Muestra un mensaje de error si la opción no es válida
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia el estado de ban para permanecer en el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Repite hasta que se seleccione una opción válida

            return valor; // Devuelve la opción seleccionada por el usuario
        }
    
    }
}
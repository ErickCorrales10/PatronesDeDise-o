namespace PatronDecorator
{
    // Clase que representa un menú para la selección de la preferencia de abordar en un vuelo
    public class MenuPreferencia
    {
        // Método para seleccionar la opción del menú de preferencia de abordaje
        public static string SeleccionMenu()
        {
            switch (Menu()) // Llama al método Menu para obtener la opción del usuario
            {
                case '1': 
                    return "Embarque Prioritario - $350";

                case '2': 
                    return "Embarque por filas - $75";

                case '3': 
                    return "Embarque de Grupo - $150";

                case '4': 
                    return "Embarque sin Asignación - $0";

                case '5':
                    return "Nada";
            }           

            return ""; // Devuelve una cadena vacía si no se selecciona ninguna opción válida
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
                // Muestra el menú de selección de preferencia al usuario
                Console.WriteLine("\n\n\n\t\t\tPreferencia\n\n");
                Console.WriteLine("\t\t1) Embarque Prioritario - $350\n");
                Console.WriteLine("\t\t\t - Permite abordar antes que los pasajeros regulares\n");
                Console.WriteLine("\t\t2) Embarque por filas - $75\n");
                Console.WriteLine("\t\t\t - Orden de abordaje organizado, comenzando por filas traseras\n");
                Console.WriteLine("\t\t3) Embarque de Grupo - $150\n");
                Console.WriteLine("\t\t\t - Agrupa pasajeros por clase de servicio o unidades familiares\n");
                Console.WriteLine("\t\t4) Embarque sin Asignación - $0\n");
                Console.WriteLine("\t\t\t - Los pasajeros abordan cuando lo deseen, sin un orden específico\n");
                Console.WriteLine("\t\t5) Regresar");
                Console.Write("\n\t\tSeleccione una opción: "); // Solicita al usuario seleccionar una opción
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la tecla presionada sin mostrarla en la consola
                
                // Valida que la opción seleccionada sea válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4'
                    && opc.KeyChar!= '5')
                    {
                        // Muestra un mensaje de error si la opción no es válida
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia el estado de ban para permanecer en el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1);

            return valor; // Devuelve la opción seleccionada por el usuario
        }
    
    }
}
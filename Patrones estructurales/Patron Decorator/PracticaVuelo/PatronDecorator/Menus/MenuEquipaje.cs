namespace PatronDecorator
{
    public class MenuEquipaje
    {
        // Método principal para seleccionar el menú de equipaje
        public static string SeleccionMenu()
        {
            char respuesta; // Variable para almacenar la respuesta del usuario
            int ban; // Bandera para controlar la salida del bucle

            // Bucle para mostrar el menú y manejar las selecciones del usuario
            do
            {
                ban = 0; // Inicializa la bandera para controlar la salida del bucle

                switch (Menu()) // Llama al método Menu para obtener la opción del usuario
                {
                    case '1': 
                        Console.Clear();
                        respuesta = CobroPeso(); // Llama al método de cobro por peso

                        // Devuelve el costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "De 0 a 23kg - $400";

                        else if (respuesta == '2')
                            return "De 23kg a 32kg - $500";
                        
                        else if (respuesta == '3')
                            return "De 32kg a 50kg - $1000";
                        
                        else if (respuesta == '4')
                            return "Nada";

                        break;

                    case '2': 
                        Console.Clear();
                        respuesta = CobroDimensiones(); // Llama al método de cobro por dimensiones

                        // Devuelve el costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Hasta 158 cm (suma de largo + ancho + alto) - $500";

                        else if (respuesta == '2')
                            return "Hasta 200 cm - $800";
                        
                        else if (respuesta == '3')
                            return "Si excede las dimensiones estándar - $1400";

                        else if (respuesta == '4')
                            return "Nada";

                        break;

                    case '3': 
                        Console.Clear();
                        respuesta = EquipajeCabina(); // Llama al método de equipaje de cabina

                        // Devuelve el costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Hasta 7 kg y dimensiones de 55 cm x 40 cm x 20 cm - $10";

                        else if (respuesta == '2')
                            return "Hasta 10 kg y dimensiones de 55 cm x 40 cm x 25 cm - $200";
                        
                        else if (respuesta == '3')
                            return "Nada";

                        break;

                    case '4': 
                        Console.Clear();
                        respuesta = EquipajeFacturado(); // Llama al método de equipaje facturado

                        // Devuelve el costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Una Maleta Facturada - $300";

                        else if (respuesta == '2')
                            return "Dos Maletas Facturadas - $540";
                        
                        else if (respuesta == '3')
                            return "Tres Maletas Facturadas - $630";
                        
                        else if (respuesta == '4')
                            return "Nada";

                        break;

                    case '5':
                        Console.Clear();
                        ban = 1; // Cambia la bandera para salir del bucle
                        break;
                }           
        
            } while (ban != 1);  // Continúa hasta que el usuario elija salir

            return ""; // Retorna vacío si no se seleccionó ninguna opción válida

        }

        // Método que muestra el menú principal y devuelve la opción seleccionada
        static char Menu()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0'; // Inicializa el valor de la opción seleccionada
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra el menú principal
                Console.WriteLine("\n\n\n\t\t\tEquipaje\n\n");
                Console.WriteLine("\t\t1) Cobro por Peso");
                Console.WriteLine("\t\t2) Cobro por Dimensiones");
                Console.WriteLine("\t\t3) Equipaje de Cabina (mano)");
                Console.WriteLine("\t\t4) Equipaje Facturado");
                Console.WriteLine("\t\t5) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la opción seleccionada sin mostrarla

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4'
                    && opc.KeyChar != '5')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se seleccione una opción válida

            return valor; // Retorna la opción seleccionada
        }

        // Método para seleccionar el cobro por peso
        static char CobroPeso()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0';  // Inicializa el valor de la opción seleccionada
            do
            {
                ban = 1; // Inicializa la bandera para continuar
                Console.Clear();
                // Muestra las opciones de cobro por peso
                Console.WriteLine("\n\n\n\t\t\tCobro por Peso\n\n");
                Console.WriteLine("\t\t1) De 0 a 23kg - $400");
                Console.WriteLine("\t\t2) De 23kg a 32kg - $500");
                Console.WriteLine("\t\t3) De 32kg a 50kg - $1000");
                Console.WriteLine("\t\t4) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la opción seleccionada sin mostrarla

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia la bandera para repetir el bucle
                        Console.ReadKey(); // Espera a que el usuario presione una tecla
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se seleccione una opción válida

            return valor; // Retorna la opción seleccionad
        }

        // Método para seleccionar el cobro por dimensiones
        static char CobroDimensiones()
        {
            int ban;
            char valor = '0';
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones de cobro por dimensiones
                Console.WriteLine("\n\n\n\t\t\tCobro Por Dimensiones\n\n");
                Console.WriteLine("\t\t1) Hasta 158 cm (suma de largo + ancho + alto) - $500");
                Console.WriteLine("\t\t2) Hasta 200 cm - $800");
                Console.WriteLine("\t\t3) Si excede las dimensiones estándar - $1400");
                Console.WriteLine("\t\t4) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true);

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1);

            return valor; // Retorna la opción seleccionada
        }

        // Método para seleccionar el equipaje de cabina
        static char EquipajeCabina()
        {
            int ban;
            char valor = '0';
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones de equipaje de cabina
                Console.WriteLine("\n\n\n\t\t\tEquipaje de Mano\n\n");
                Console.WriteLine("\t\t1) Hasta 7 kg y dimensiones de 55 cm x 40 cm x 20 cm - $10");
                Console.WriteLine("\t\t2) Hasta 10 kg y dimensiones de 55 cm x 40 cm x 25 cm - $200");
                Console.WriteLine("\t\t3) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true);

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se seleccione una opción válida

            return valor; // Retorna la opción seleccionada
        }

        // Método para seleccionar el equipaje facturado
        static char EquipajeFacturado()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0'; // Inicializa el valor de la opción seleccionada
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones de equipaje facturado
                Console.WriteLine("\n\n\n\t\t\tEquipaje Facturado\n\n");
                Console.WriteLine("\t\t1) Una Maleta Facturada - $300");
                Console.WriteLine("\t\t2) Dos Maletas Facturadas - $540");
                Console.WriteLine("\t\t3) Tres Maletas Facturadas - $630");
                Console.WriteLine("\t\t4) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true);

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se seleccione una opción válida

            return valor; // Retorna la opción seleccionada
        }
    
    
    }
}
namespace PatronDecorator
{
    public class MenuComida
    {
        // Método principal para seleccionar el menú de comida
        public static string SeleccionMenu()
        {
            char respuesta;
            int ban;

            // Bucle para mostrar el menú y manejar las selecciones del usuario
            do
            {
                ban = 0; // Inicializa la bandera para controlar la salida del bucle

                switch (Menu()) // Llama al método Menu para obtener la opción del usuario
                {
                    case '1': 
                        Console.Clear();
                        respuesta = Combos(); // Llama al método de combos

                        // Devuelve la comida y su costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Pizza, Papas y Soda - $500";

                        else if (respuesta == '2')
                            return "Ensalada César, Barrita Granola y Agua Mineral - $600";
                        
                        else if (respuesta == '3')
                            return "Sándwich de Pollo, Chips y Jugo de Naranja - $400";

                        else if (respuesta == '4')
                            return "Plato de Pasta, Pan con Mantequilla y Vino - $800";
                        
                        else if (respuesta == '5')
                            return "Nada";

                        break;

                    case '2': 
                        Console.Clear();
                        respuesta = Bebidas(); // Llama al método de bebidas

                        // Devuelve la comida y su costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Agua Mineral - $45";

                        else if (respuesta == '2')
                            return "Jugo de Naranja - $63";
                        
                        else if (respuesta == '3')
                            return "Café - $45";

                        else if (respuesta == '4')
                            return "Té Frío - $45";

                        else if (respuesta == '5')
                            return "Refresco - $45";

                        else if (respuesta == '6')
                            return "Nada";

                        break;

                    case '3': 
                        Console.Clear();
                        respuesta = ProdctosIndividuales(); // Llama al método de productos invidviduales

                        // Devuelve la comida y su costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Sándwich de Pollo - $90";

                        else if (respuesta == '2')
                            return "Ensalada César - $90";
                        
                        else if (respuesta == '3')
                            return "Plato de Pasta - $108";

                        else if (respuesta == '4')
                            return "Hamburguesa con Tocino - $100";
                        
                        else if (respuesta == '5')
                            return "Nada";

                        break;

                    case '4': 
                        Console.Clear();
                        respuesta = Aperitivos(); // Llama al método de aperitivos

                        // Devuelve la comida y su costo basado en la opción seleccionada por el usuario
                        if (respuesta == '1')
                            return "Nueces Mixtas - $90";

                        else if (respuesta == '2')
                            return "Galletas Saladas - $54";
                        
                        else if (respuesta == '3')
                            return "Barritas de Granola - $63";

                        else if (respuesta == '4')
                            return "Palomitas de Maíz - $70";
                        
                        else if (respuesta == '5')
                            return "Nada";

                        break;

                    case '5':
                        Console.Clear();
                        ban = 1; // Cambia la bandera para salir del bucle
                        break;
                }           
        
            } while (ban != 1); // Continúa hasta que el usuario elija salir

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
                Console.WriteLine("\n\n\n\t\t\tComida\n\n");
                Console.WriteLine("\t\t1) Combos");
                Console.WriteLine("\t\t2) Bebidas");
                Console.WriteLine("\t\t3) Productos Individuales");
                Console.WriteLine("\t\t4) Aperitivos");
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

        // Método para seleccionar un combo de comida
        static char Combos()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0'; //Inicializa el valor de la opción seleccionada
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones del los combos
                Console.WriteLine("\n\n\n\t\t\tCombos\n\n");
                Console.WriteLine("\t\t1) Pizza, Papas y Soda - $500");
                Console.WriteLine("\t\t2) Ensalada César, Barrita Granola y Agua Mineral - $600");
                Console.WriteLine("\t\t3) Sándwich de Pollo, Chips y Jugo de Naranja - $400");
                Console.WriteLine("\t\t4) Plato de Pasta, Pan con Mantequilla y Vino - $800");
                Console.WriteLine("\t\t5) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la opción seleccionada sin mostrala

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4'
                    && opc.KeyChar != '5')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia el valor de la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se selecciona una opción válida

            return valor; // Retorna el valor seleccioando por el usuario
        }


        // Método para seleccionar una bebida
        static char Bebidas()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0'; // Inicializa el valor de la opción seleccionada
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones de las bebidas
                Console.WriteLine("\n\n\n\t\t\tBebidas\n\n");
                Console.WriteLine("\t\t1) Agua Mineral - $45");
                Console.WriteLine("\t\t2) Jugo de Naranja - $63");
                Console.WriteLine("\t\t3) Café - $45");
                Console.WriteLine("\t\t4) Té Frío - $45");
                Console.WriteLine("\t\t5) Refresco - $45");
                Console.WriteLine("\t\t6) Regresar");
                Console.Write("\n\t\tSeleccione una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true); // Lee la opción seleccionada por el usuario sin mostrarla

                // Verifica si la opción seleccionada es válida
                if (opc.KeyChar != '1'
                    && opc.KeyChar != '2'
                    && opc.KeyChar != '3'
                    && opc.KeyChar != '4'
                    && opc.KeyChar != '5'
                    && opc.KeyChar != '6')
                    {
                        Console.WriteLine("\n\n\t\tSeleccione una opción válida!!"); 
                        ban = 0; // Cambia el valor de la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que el usuario seleccione una opción válida

            return valor; // Retirna el valor seleccionada por el usuario
        }

        // Método para seleccionar un producto individual
        static char ProdctosIndividuales()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0'; // Inicializa el valor de la opción seleccionado

            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones de los productos individuales
                Console.WriteLine("\n\n\n\t\t\tProductos Individuales\n\n");
                Console.WriteLine("\t\t1) Sándwich de Pollo - $90");
                Console.WriteLine("\t\t2) Ensalada César - $90");
                Console.WriteLine("\t\t3) Plato de Pasta - $108");
                Console.WriteLine("\t\t4) Hamburguesa con Tocino - $100");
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
                        ban = 0; // Cambia el valor de la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se seleccionada una opción válida

            return valor; // Retorna el valor seleccionado por el usuario
        }

        // Método para selecionar un aperitivo
        static char Aperitivos()
        {
            int ban; // Bandera para controlar la salida del bucle
            char valor = '0'; // Inicializa el valor de la opción seleccionado
            do
            {
                ban = 1;
                Console.Clear();
                // Muestra las opciones de aperitivos
                Console.WriteLine("\n\n\n\t\t\tAperitivos\n\n");
                Console.WriteLine("\t\t1) Nueces Mixtas - $90");
                Console.WriteLine("\t\t2) Galletas Saladas - $54");
                Console.WriteLine("\t\t3) Barritas de Granola - $63");
                Console.WriteLine("\t\t4) Palomitas de Maíz - $70");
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
                        ban = 0; // Cambia el valor de la bandera para repetir el bucle
                        Console.ReadKey();
                    }
                    else
                        valor = opc.KeyChar; // Asigna la opción válida al valor a devolver
                
                }while (ban != 1); // Continúa hasta que se seleccionada una opción válida

            return valor; // Retorna la opción seleccionada por el usuario
        }
    }
}
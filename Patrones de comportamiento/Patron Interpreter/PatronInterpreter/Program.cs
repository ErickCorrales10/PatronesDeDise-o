namespace PatronInterpreter
{
    class Program
    {
        static void Main(string[] args)
        {
            // Atributos de la clase
            int num1;
            int num2;
            char opc = Menu(); // Selección de la opción del menú

            // Validar la salida del programa
            if (opc.Equals('0'))
            {
                Console.Clear();                
                Console.WriteLine("\n\n\t\tHasta luego!");
                Environment.Exit(0);
            }

            (num1, num2) = IngresarValores(); // Asignación a los valores a operar

            // Switch para asignar el valor a la expresión a evaluar
            string expresion = opc switch
            {
                '1' => $"{num1} + {num2}",
                '2' => $"{num1} - {num2}",
                '3' => $"{num1} * {num2}",
                '4' => $"{num1} / {num2}",
                '5' => $"{num1} ^ {num2}",
                _ => ""
            };
        
            // Analizar la expresión y construir el árbol
            IExpression arbol = Analizador.Analizar(expresion);

            // Interpretar el árbol para obtener el resultado
            int resultado = arbol.Interpretar();
                
            // Mostrar el resultado
            Console.Clear();
            Console.WriteLine($"\n\n\n\t\t\t\tOperación\n\n\t\t\t{expresion} = {resultado}");
            Console.ReadKey();
        }

        // Método para seleccionar una opción del menú
        static char Menu()
        {
            char opcion = '0';
            int ban;

            do
            {
                // Opciones del menú
                ban = 0;
                Console.Clear();
                Console.WriteLine("\t\t\tExpresiones aritméticas\n\n");
                Console.WriteLine("\t\t1. Suma");
                Console.WriteLine("\t\t2. Resta");
                Console.WriteLine("\t\t3. Multiplicación");
                Console.WriteLine("\t\t4. División");
                Console.WriteLine("\t\t5. Exponente");
                Console.WriteLine("\t\t0. Salir\n");
                Console.Write("\tIngrese una opción: ");
                ConsoleKeyInfo opc = Console.ReadKey(true); // Captura la opción del usuario sin monstrarla

                // Verifica la opción seleccionada
                if (opc.KeyChar != '1' &&
                    opc.KeyChar != '2' &&
                    opc.KeyChar != '3' &&
                    opc.KeyChar != '4' &&
                    opc.KeyChar != '5' &&
                    opc.KeyChar != '0')
                {
                    Console.WriteLine("\n\n\t\tOpción inválida. Intente de nuevo.");
                    ban = 1;
                    Console.ReadKey();
                }
                else
                    opcion = opc.KeyChar; // Asignación de la opción seleccionada

            }while (ban != 0);

            return opcion; // Retorno del valor 
            
        }

        // Método para ingresar los valores a operar
        static (int, int) IngresarValores()
        {
            // Variables de la función
            int num1;
            int num2;
            string? entrada;

            // Ciclo para repetir hasta que se ingresen valores correctos
            while (true)
            {
                Console.Clear();
                Console.Write("\n\n\t\tIngresa el primer operando: ");
                entrada = Console.ReadLine();

                // Verificar que se ingrese un valor númerico
                if (int.TryParse(entrada, out num1))
                {
                    // Ciclo para repetir hasta que se ingrese un valor correcto
                    while (true)
                    {
                        entrada = "";
                        Console.Write("\n\n\t\tIngresa el segundo operando: ");
                    
                        entrada = Console.ReadLine();
                    
                        // Verificar que se ingrese un valor númerico
                        if (int.TryParse(entrada, out num2)) break;
                        else
                            Console.WriteLine("\n\n\t\t\tValor inválido. Ingrese un número entero.");
                            Console.ReadKey();
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("\n\n\t\t\tValor inválido. Intente de nuevo.\n\n");
                    Console.ReadKey();
                }
                
            }
            
            return (num1, num2); // Tupla de valores a regresar

        }
    }
}

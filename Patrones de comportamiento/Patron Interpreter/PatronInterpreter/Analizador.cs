namespace PatronInterpreter
{
    // Clase para analizar y construir el árbol de expresiones
    // En este ejemplo simple, se asume que la expresion tiene el formato "número 
    // operador número"
    public class Analizador
    {
        public static IExpression Analizar(string expresion)
        {
            // Se divide en partes separadas por espacios en blanco
            string[] partes = expresion.Split(' '); 

            // Partes del array para los valores de la operación
            IExpression izquierda = new Numero(int.Parse(partes[0]));
            IExpression derecha = new Numero(int.Parse(partes[2]));

            // Guarda la parte del array para el operador
            string operador = partes[1];

            // Expresion Switch
            return operador switch
            {
                "+" => new Suma(izquierda, derecha),
                "-" => new Resta(izquierda, derecha),
                "*" => new Multiplicacion(izquierda, derecha),
                "/" => new Division(izquierda, derecha),
                "^" => new Exponente(izquierda, derecha),
                _ => throw new ArgumentException("Operador inválido o argumentos nulos")
            };
        }
    }
}
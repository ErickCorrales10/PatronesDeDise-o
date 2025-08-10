namespace PatronInterpreter
{
    // Clase para representar un número
    public class Numero : IExpression
    {
        // Campo para almacenar el valor 
        private int _valor;

        // Constructor que inicializa el número con el valor dado
        public Numero(int valor) => _valor = valor;

        // Método para interpretar el número y devolver su valor
        public int Interpretar() => _valor;
    }
}
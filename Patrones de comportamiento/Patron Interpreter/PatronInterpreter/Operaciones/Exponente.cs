namespace PatronInterpreter
{
    // Clase para representar la Exponenciación
    public class Exponente : IExpression
    {
        // Atributos de la clase
        private IExpression _izquierda;
        private IExpression _derecha;

        // Constructor de la clase para la exponenciación
        public Exponente(IExpression izquierda, IExpression derecha)
        {
            _izquierda = izquierda;
            _derecha = derecha;
        }

        // Implementación del método para realizar la operación
        public int Interpretar() => (int) Math.Pow(_izquierda.Interpretar(), _derecha.Interpretar());
    }
}
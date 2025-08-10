namespace PatronInterpreter
{
    // Clase para representar la Multiplicación
    public class Multiplicacion : IExpression
    {
        // Atributos de la clse
        private IExpression _izquierda;
        private IExpression _derecha;

        // Constructor para inicializar los atributos de la multiplicación
        public Multiplicacion(IExpression izquierda, IExpression derecha)
        {
            _izquierda = izquierda;
            _derecha = derecha;
        }

        // Implementación del método para realizar la operación
        public int Interpretar() => _izquierda.Interpretar() * _derecha.Interpretar();
    }
}
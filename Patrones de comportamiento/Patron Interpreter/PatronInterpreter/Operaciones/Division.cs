namespace PatronInterpreter
{
    // Clase para representar la División
    public class Division : IExpression
    {
        // Campos de la clase
        private IExpression _izquierda;
        private IExpression _derecha;

        // Constructor de la clase para la división
        public Division(IExpression izquierda, IExpression derecha)
        {
            _izquierda = izquierda;
            _derecha = derecha;
        }

        // Implementación del método realizar la operación
        public int Interpretar() => _izquierda.Interpretar() / _derecha.Interpretar();
    }
}
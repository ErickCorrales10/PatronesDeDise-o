namespace PatronInterpreter
{
    // Interfaz para todas las expresiones
    public interface IExpression
    {
        int Interpretar(); // Evalúa las expresiones izquierda y derecha y realiza la operación correspondiente
    }
}
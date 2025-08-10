namespace PatronFlyweight
{
    // En la clase arbol se toman valores de ubicacion (por coordenadas)
    public class Tree
    {
        // Se toman los valores de coordenadas en un plano de 2 dimenciones ademas del tipo de arbol
        private int _x;
        private int _y;
        private TreeType _type;

        // El arbol se crea con respecto al tipo de arbol creado y con sus coordenadas
        public Tree(int x, int y, TreeType type)
        {
            _x = x;
            _y = y;
            _type = type;
        }

        // Se retorna el valor de las coordenadas en base al tipo
        public void Display()
        {
            _type.Display(_x, _y);
        }
    }
}
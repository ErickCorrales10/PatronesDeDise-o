namespace PatronFlyweight
{
    // Se crea la clase publica para hacer referencia a sus datos y definir el tipo de arbol
    public class TreeType
    {
        // Cada uno de los arboles tienen ciertas caracteristicas en este ejemplo se observan
        // el nombre, color y tipo de textura de los arboles
        public string Name { get; private set; }
        public string Color { get; private set; }
        public string Texture { get; private set; }

        // Se hace un constructor para el arbol con sus caracteristicas
        public TreeType(string name, string color, string texture)
        {
            Name = name;
            Color = color;
            Texture = texture;
        }
        
        // Se crea el metodo "Display" para mostrar el arbol creado con su posicion y
        // demás caracteristicas
        public void Display(int x, int y)
        {
            Console.WriteLine($"\nMostrando árbol de tipo '{Name}' en la posición ({x}, {y}) con color {Color} y textura {Texture}");
        }
    }
}
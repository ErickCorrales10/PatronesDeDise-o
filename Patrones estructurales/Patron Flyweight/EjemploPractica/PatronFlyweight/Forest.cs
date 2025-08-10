namespace PatronFlyweight
{
    // Se crea la clase "Forest" para simular que se crea un bosque en un escenario de videojuegos
    public class Forest
    {
        // Se crea una lista privada en la cual se almacenan todos los arboles creados
        private List<Tree> _trees = new List<Tree>();
        // Se utiliza el metodo publico "PlantTree" para simular que se plantan los arboles
        // Tomando todos los valores como referencias
        public void PlantTree(int x, int y, string name, string color, string texture)
        {
            // Se juntan los valores de las clases en un solo valor el cual es "tree" para eso se
            // hace referencia al tipo de arbol y a la fabrica
            TreeType type = TreeFactory.GetTreeType(name, color, texture);
            Tree tree = new Tree(x, y, type);
            _trees.Add(tree);
        }

        // Por ultimo se crea el metodo para mostrar los arboles con todas sus caracteristicas
        public void DisplayTrees()
        {
            foreach (var tree in _trees)
            {
                tree.Display();
            }
        }
    }
}
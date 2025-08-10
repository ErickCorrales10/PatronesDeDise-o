namespace PatronFlyweight
{
    // Se crea la clase "TreeFactory" para hacer referencia en el lugar donde se van a crear
    // Todos los arboles utilizando las caracteristicas de el tipo de arbol (TreeTyoe)
    public class TreeFactory
    {
        // Se crea un diccionario en el cual se obtendran los tipos de arboles
        // y se crearan nuevos tipos
        private static Dictionary<string, TreeType> _treeTypes = new
        Dictionary<string, TreeType>();
        
        // La clase estatica TreeType obtendra los valores del tipo de arbol generados
        public static TreeType GetTreeType(string name, string color, string texture)
        {
            // Se crea un valor llamado "key" de tipo "string" el cual obtendra los valores
            // de los arboles almacenados y creados en base a sus caracteristicas
            string key = $"{name}-{color}-{texture}";
            // Con dichas caracteristicas obtenidas se toma una decision en donde
            // al utilizar el diccionario anteriormente creado se dicierne si el arbol es nuevo
            // o si no lo es, debido a que en este metodo se pasa por primera vez al estar como valor
            // vacio, se crea el tipo de arbol y lo manda como nuevo
            if (!_treeTypes.ContainsKey(key))
            {
                Console.WriteLine($"Creando nuevo tipo de árbol: {name}\n");
                _treeTypes[key] = new TreeType(name, color, texture);
            }
            // Cuando el valor "key" vuelve a pasar ya tiene un valor almacenado y si el nuevo arbol
            // que se crea es igual al anterior pasa como reutilizado
            else
            {
                Console.WriteLine($"Reutilizando tipo de árbol existente:{name}\n");
            }

            // Y este retorna todo el tipo de arboles creado en base a sus caracteristicas
            return _treeTypes[key];
        }

    }
}
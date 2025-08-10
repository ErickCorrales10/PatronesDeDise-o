namespace PatronIterator
{
    // Clase para la colección tipo Cola
    public class Cola<T> : IIterable<T>
    {
        // Campo para guardar la colección
        private Queue<T> _elementos = new Queue<T>();

        // Método para agregar elementos a la colección
        public void Agregar(T elemento) => _elementos.Enqueue(elemento);

        // Método para sacar un elemento de la colección
        public T Sacar()
        {
            // Validación para saber si la colección está vacía
            if (_elementos.Count == 0)
                throw new InvalidOperationException("La cola está vacía.");
            
            return _elementos.Dequeue(); // Devuelve y elimina el elemento sacado de la colección
        }

        // Método para crear un iterador para la colección
        public IIterator<T> CrearIterador() => new IteradorColecciones<T>(_elementos);
    }
}
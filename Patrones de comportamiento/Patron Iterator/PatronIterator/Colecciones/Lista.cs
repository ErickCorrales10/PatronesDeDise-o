namespace PatronIterator
{
    // Clase para la colección tipo Lista
    public class Lista<T> : IIterable<T>
    {
        // Campo para guardar la colección
        public List<T> _elementos = new List<T>();

        // Método para agregar elementos a la colección
        public void Agregar(T elemento) => _elementos.Add(elemento);

        // Método para eliminar elementos de la colección
        public bool Eliminar(T elemento)
        {
            // Validación para saber si la colección está vacía
            if (_elementos.Count == 0)
                throw new InvalidOperationException("La cola está vacía.");

            return _elementos.Remove(elemento); // Elimina el elemento de la lista y devuelve true si se logro
        }

        // Método para crear un iterador para la colección
        public IIterator<T> CrearIterador() => new IteradorColecciones<T>(_elementos);

    }
}
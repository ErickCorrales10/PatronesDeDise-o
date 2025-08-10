using System.Runtime.CompilerServices;

namespace PatronIterator
{
    // Clase para la colección tipo Pila
    public class Pila<T> : IIterable<T>
    {
        // Campo para guardar la colección
        private Stack<T> _elementos = new Stack<T>();

        // Método para agregar un elemento a la pila
        public void Agregar(T elemento) => _elementos.Push(elemento);

        // Método para sacar un elemento de la pila
        public T Sacar()
        {
            // Validación de que la colección tenga elementos
            if (_elementos.Count == 0)
                throw new InvalidOperationException("La pila está vacía");
            
            return _elementos.Pop(); // Devuelve y elimina el elemento sacado de la colección
        }

        // Método para crear un iterador para la colección
        public IIterator<T> CrearIterador() => new IteradorColecciones<T>(_elementos);
    }
}
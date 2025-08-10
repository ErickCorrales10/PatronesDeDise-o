using System.Diagnostics;

namespace PatronIterator
{
    // Clase para crear los iteradores de manera genérica
    public class IteradorColecciones<T> : IIterator<T>
    {
        // Campos de la clase
        private IEnumerator<T> _enumerator;
        private bool _siguiente;

        // Constructor que inicializa el iterador con los elementos de la colección
        public IteradorColecciones(IEnumerable<T> coleccion)
        {
            _enumerator = coleccion.GetEnumerator();
            _siguiente = _enumerator.MoveNext();
        } 

        // Implementación del método para obtener el elemento actual
        public T Actual()
        {
            // Validación de que haya elementos en la colección
            if (!_siguiente)
                throw new InvalidOperationException("No hay elementos");

            return _enumerator.Current; // Devuelve el elemento actual de la colección
        } 

        // Implementación del método para saber si hay un elemento siguiente
        public bool TieneSiguiente() => _siguiente;

        // Implementación del método para avanzar al siguiente elemento
        public void Siguiente()
        {
            if (_siguiente)
                _siguiente = _enumerator.MoveNext(); 
        } 
    }
}
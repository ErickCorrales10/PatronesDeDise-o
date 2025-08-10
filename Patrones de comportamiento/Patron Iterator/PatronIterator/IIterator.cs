namespace PatronIterator
{
    // Interfaz para crear un Iterador
    public interface IIterator<T>
    {
        // Método para obtener el elemento actual de la colección
        T Actual();

        // Método para verificar si hay un elemento siguiente en la colección
        bool TieneSiguiente();

        // Método para avanzar al siguiente elemento de la colección
        void Siguiente();
    }
}
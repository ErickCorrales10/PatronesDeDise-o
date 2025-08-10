namespace PatronIterator
{
    // Interfaz para una colección iterable
    public interface IIterable<T>
    {
        IIterator<T> CrearIterador(); // Crear Iterador
    }
}
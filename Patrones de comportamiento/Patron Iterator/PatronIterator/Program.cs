namespace PatronIterator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creación de las colecciones iterables

            var _lista = new Lista<string>();
            _lista.Agregar("Elemento 1");
            _lista.Agregar("Elemento 2");
            _lista.Agregar("Elemento 3");

            var _pila = new Pila<string>();
            _pila.Agregar("Elemento de la pila 1");
            _pila.Agregar("Elemento de la pila 2");
            _pila.Agregar("Elemento de la pila 3");

            var _cola = new Cola<string>();
            _cola.Agregar("Elemento de la cola 1");
            _cola.Agregar("Elemento de la cola 2");
            _cola.Agregar("Elemento de la cola 3");


            // Mostrar los elementos de las colecciones
            
            Console.Clear();
            Console.WriteLine("\n\n\t\tIterando la lista:");
            var iteradorLista = _lista.CrearIterador();

            while (iteradorLista.TieneSiguiente())
            {
                Console.WriteLine(iteradorLista.Actual());
                iteradorLista.Siguiente();
            }

            Console.WriteLine("\n\n\t\tIterando la pila:");
            var iteradorPila = _pila.CrearIterador();

            while (iteradorPila.TieneSiguiente())
            {
                Console.WriteLine(iteradorPila.Actual());
                iteradorPila.Siguiente();
            }

            Console.WriteLine("\n\n\t\tIterando la cola:");
            var iteradorCola = _cola.CrearIterador();
            
            while (iteradorCola.TieneSiguiente())
            {
                Console.WriteLine(iteradorCola.Actual());
                iteradorCola.Siguiente();
            }

            Console.ReadKey();
        }

    }
}

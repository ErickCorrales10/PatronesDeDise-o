namespace PatronDecorator
{
    // Clase abstracta que extiende la clase Vuelo
    // Esta clase sirve como base para los decoradores que añaden características a un vuelo existente
    public abstract class VueloDecorator :  Vuelo
    {
        // Atributo que almacena el vuelo existente
        protected Vuelo _vuelo;

        // Constructor que recibe un vuelo como parámetro
        // Este constructor se utiliza para inicializar el decorador con el vuelo existente
        public VueloDecorator(Vuelo vuelo)
        {
            _vuelo = vuelo;
        }
    }
}
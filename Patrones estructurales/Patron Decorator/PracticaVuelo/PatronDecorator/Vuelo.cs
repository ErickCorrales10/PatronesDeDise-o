namespace PatronDecorator
{
    // Clase abstracta que representa un vuelo
    // Esta clase sirve como base para otros tipos de vuelos que puedan tener costos y descripciones específicas
    public abstract class Vuelo
    {
        // Propiedad abstracta 'Costo' que debe ser implementada en las clases derivadas
        public abstract double Costo { get; }

        // Método abstracto 'Descripcion' que debe ser implementado en las clases derivadas
        public abstract string Descripcion();
    }
}
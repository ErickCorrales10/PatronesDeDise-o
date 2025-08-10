namespace PatronDecorator
{
    // Clase concreta que representa un vuelo básico
    // Hereda de la clase abstracta Vuelo y proporciona implementación específica para el vuelo básico
    public class VueloBasico : Vuelo
    {
        // Propiedad Costo que devuelve el costo del vuelo básico
        public override double Costo => 1500;

        // Método Descripcion que devuelve la descripción del vuelo básico
        public override string Descripcion() => $"Vuelo Básico: ${Costo}";
    }
}
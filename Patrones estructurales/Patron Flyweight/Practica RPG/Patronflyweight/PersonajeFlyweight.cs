
namespace PatronFlyweight
{
    // Clase que representa la información compartida entre varios personajes usando el patrón Flyweight
    public class PersonajeFlyweight
    {
        // Propiedades que definen los atributos compartidos de un personaje
        public string TipoPersonaje { get; } // Tipo del personaje
        public List<string> Habilidades { get; } // Habilidades del personaje
        public string Arma { get; } // Arma del personaje
        public int FuerzaBase { get; } // Fuerza del personaje
        public int DefensaBase { get; } // Defensa del personaje


        // Constructor que inicializa las propiedades del personaje
        public PersonajeFlyweight(string tipoPersonaje, List<string> habilidades, string arma, int fuerzaBase, int defensaBase)
        {
            TipoPersonaje = tipoPersonaje;
            Habilidades = habilidades;
            Arma = arma;
            FuerzaBase = fuerzaBase;
            DefensaBase = defensaBase;
        }

        // Método que muestra la información del personaje
        public void MostrarInformacion()
        {
            Console.WriteLine($"Tipo personaje: {TipoPersonaje}");
            Console.WriteLine($"Habilidades: {string.Join(", ", Habilidades)}");
            Console.WriteLine($"Arma: {Arma}");
            Console.WriteLine($"Fuerza Base: {FuerzaBase}");
            Console.WriteLine($"Defensa Base: {DefensaBase}");
            Console.WriteLine();
        }
    }
}
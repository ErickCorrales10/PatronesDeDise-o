namespace PatronFlyweight
{
    // Clase que representa un personaje en el juego, utilizando el patrón Flyweight
    public class Personaje
    {
        // Campo privado que referencia un objeto Flyweight con información compartida entre personajes
        private PersonajeFlyweight _personajeFlyweight;

        // Campos públicos que representan la información específica del personaje
        public string Nombre { get; set; }
        public int Vida { get; set; }
        public (int x, int y) Posicion { get; set; }


        // Constructor que inicializa un personaje con sus atributos específicos
        // y una referencia al Flyweight compartido
        public Personaje(string nombre, PersonajeFlyweight personajeFlyweight, int vida, (int x, int y) posicion)
        {
            Nombre = nombre; // Nombre del personaje
            _personajeFlyweight = personajeFlyweight; // Asigna el Flyweight con datos compartidos
            Vida = vida; // Vida del personaje
            Posicion = posicion; // Posicion del personaje
        }

        // Método que muestra el estado del personaje, incluyendo su información específica y el Flyweight compartido
        public void MostrarEstado()
        {
            Console.WriteLine($"Personaje: {Nombre}, Vida: {Vida}, Posicion: ({Posicion.x}, {Posicion.y})");
            _personajeFlyweight.MostrarInformacion();
        }
    
    }
}
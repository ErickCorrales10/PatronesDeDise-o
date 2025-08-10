namespace PatronFlyweight
{
    // Clase que actúa como una fábrica para crear y gestionar instancias de 'PersonajeFlyweight'
    // Implementa el patrón Flyweight para evitar duplicados y reducir el uso de memoria
    public class FlyweightFactory
    {
        // Diccionarrio que almacena los objetos 'PersonajeFlyweight' según el tipo de personaje
        private Dictionary<string, PersonajeFlyweight> _flyweights = new Dictionary<string, PersonajeFlyweight>();

        // Método que devuelve un objeto 'PersonajeFlyweight' según el tipo de personaje
        public PersonajeFlyweight ObtenerFlyweight(string tipoPersonaje)
        {
            // Si el tipo de personaje solicitado no está en el diccionario, se crea una nueva instancia
            if (!_flyweights.ContainsKey(tipoPersonaje))
            {
                // Verifica el tipo personaje y crea el objeto 'PersonajeFlyweight' con sus características
                if (tipoPersonaje == "Guerrero")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Guerrero",
                        new List<string> {"Ataque fuerte", "Defensa Alta"},
                        "Espada",
                        15,
                        10
                    );
                }

                else if (tipoPersonaje == "Mago")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Mago",
                        new List<string> {"Lanzar Fuego", "Curación"},
                        "Bastón Mágico",
                        8,
                        5
                    );
                }

                else if (tipoPersonaje == "Demonio")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Demonio",
                        new List<string> {"Ataque Espiritual", "Fuego Eterno"},
                        "Maza",
                        12,
                        10
                    );
                }

                else if(tipoPersonaje == "Arquero")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Arquero",
                        new List<string> {"Uso de arcos", "Velocidad de Ataque"},
                        "Arco",
                        8,
                        8
                    );
                }

                else if (tipoPersonaje == "Gladiador")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Gladiador",
                        new List<string> {"Golpe Aplastante", "Bloqueo Endurecido"},
                        "Espada Larga",
                        10,
                        10
                    );
                }

                else if (tipoPersonaje == "Monje")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Monje",
                        new List<string> {"Hechizo Divino", "Resistencia a Maldición"},
                        "Bastón",
                        8,
                        8
                    );
                }

                else if (tipoPersonaje == "Pirata")
                {
                    _flyweights[tipoPersonaje] = new PersonajeFlyweight(
                        "Pirata",
                        new List<string> {"Corte de Sable", "Disparo de Pistola"},
                        "Sable y Pistola",
                        8,
                        7
                    );
                }
            }

            return _flyweights[tipoPersonaje]; // Devuelve el 'PersonajeFlyweght' correspondiente al tipo solicitado
        }
    
    }
}
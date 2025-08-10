namespace PatronChainAndCommand
{
    // Clase para representar las acciones del jugador
    public class Jugador
    {
        // Método para atacar al objetivo con la cantidad de puntos proporcionados
        public void Atacar(string jugador, string objetivo, int puntos) =>
            Console.WriteLine($"\tEl jugador {jugador} ha atacando a {objetivo} con {puntos} puntos de ataque\n");

        // Método para defender al objetivo con la cantidad de puntos proporcionados
        public void Defender(string jugador, string objetivo, int puntos) =>
            Console.WriteLine($"\tAplicando defensa a {objetivo} por parte de {jugador} con un aumento de {puntos} puntos de defensa\n");

        // Método para curar al objetivo con la cantidad de puntos proporcionados
        public void Curar(string jugador, string objetivo, int puntos) =>
            Console.WriteLine($"\tEl jugador {jugador} ha curando a {objetivo} con {puntos} puntos de curación\n");
    }
}
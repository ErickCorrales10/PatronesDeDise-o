using PatronFlyweight; // Puedes añadir el namespace de las otras clases o puedes usar el namespace para esta clase también
class Program
{
    static void Main(string[] args)
    {
        // Se crea el valor "forest" usando de referencia la clase "Forest"
        // para poder crear los arboles
        Forest forest = new Forest();

        // Plantamos árboles en diferentes posiciones con algunas especies compartidas
        forest.PlantTree(1, 1, "Pino", "Verde", "Suave");
        forest.PlantTree(2, 2, "Pino", "Verde", "Suave");
        forest.PlantTree(3, 3, "Roble", "Marrón", "Rugosa");
        forest.PlantTree(4, 4, "Roble", "Marrón", "Rugosa");
        forest.PlantTree(5, 5, "Abeto", "Verde Oscuro", "Áspera");

        // Y se muestran todos los árboles plantados
        forest.DisplayTrees();
        Console.ReadLine();
    }   
}
namespace PatronFlyweight
{
    class Program
    {
        public static void Main(string[] args)
        {
            // Crea una instancia de FlyweightFactory, que se encargará de gestionar los objetos Flyweight
            FlyweightFactory personajes = new FlyweightFactory();

            // Crear personajes utilizando el Flyweight
            Personaje guerrero = new Personaje("Nika", personajes.ObtenerFlyweight("Guerrero"), 100, (0, 0));
            Personaje mago = new Personaje("Merlín", personajes.ObtenerFlyweight("Mago"), 80, (100, 0));
            Personaje demonio = new Personaje("Lucifer", personajes.ObtenerFlyweight("Demonio"), 120, (50, 50));
            Personaje arquero =  new Personaje("Lególas", personajes.ObtenerFlyweight("Arquero"), 90, (10, 20));
            Personaje gladiador = new Personaje("Máximo", personajes.ObtenerFlyweight("Gladiador"), 85, (50, 70));
            Personaje monje = new Personaje("Tan Xu", personajes.ObtenerFlyweight("Monje"), 80, (100, 100));
            Personaje pirata = new Personaje("Dracule Mihawk", personajes.ObtenerFlyweight("Pirata"), 98, (500, 100));
            Personaje guerrero2 = new Personaje("Maribel", personajes.ObtenerFlyweight("Guerrero"), 110, (50, 80));

            Console.Clear();
            
            // Mostrar información de los personajes
            guerrero.MostrarEstado();
            mago.MostrarEstado();
            demonio.MostrarEstado(); 
            arquero.MostrarEstado();
            gladiador.MostrarEstado();
            monje.MostrarEstado();
            pirata.MostrarEstado();
            guerrero2.MostrarEstado();

            Console.ReadKey();
        }
    }
}

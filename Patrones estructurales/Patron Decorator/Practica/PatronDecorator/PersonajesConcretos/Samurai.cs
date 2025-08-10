namespace PatronDecorator
{
    public class Samurai : Personaje
    {
        public override double Velocidad => 85;

        public override double Resistencia => 95;

        public override string Nombre => "Samurai del Amanecer";

        public override string Vestimenta => "Armadura Tradicional y katana";

        public override void Descripcion() => Console.WriteLine($"\t{Nombre}: \n" +
        $"\t\tVelocidad: {Velocidad} km/h\n" +
        $"\t\tResistencia: {Resistencia} puntos\n" +
        $"\t\tVestimenta: {Vestimenta}\n");
    }
}
namespace PatronDecorator
{
    public class Mago : Personaje
    {
        public override double Velocidad => 70;

        public override double Resistencia => 60;

        public override string Nombre => "Merlín";

        public override string Vestimenta => "Túnica larga con capucha y báculo";

        public override void Descripcion() => Console.WriteLine($"\t{Nombre}: \n" +
        $"\t\tVelocidad: {Velocidad} km/h\n" +
        $"\t\tResistencia: {Resistencia} puntos\n" +
        $"\t\tVestimenta: {Vestimenta}\n");
    }
}
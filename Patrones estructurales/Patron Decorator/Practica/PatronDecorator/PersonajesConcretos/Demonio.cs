namespace PatronDecorator
{
    public class Demonio : Personaje
    {
        public override double Velocidad => 75;

        public override double Resistencia => 99;

        public override string Nombre => "Demonio de la Noche";

        public override string Vestimenta => "Armadura Oscura con Cuernos y Garras";

        public override void Descripcion() => Console.WriteLine($"\t{Nombre}: \n" +
        $"\t\tVelocidad: {Velocidad} km/h\n" +
        $"\t\tResistencia: {Resistencia} puntos\n" +
        $"\t\tVestimenta: {Vestimenta}\n");
    }
}
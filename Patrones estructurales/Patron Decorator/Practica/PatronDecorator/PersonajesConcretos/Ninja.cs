namespace PatronDecorator
{
    public class Ninja : Personaje
    {
        public override double Velocidad => 95;

        public override double Resistencia => 80;

        public override string Nombre => "Ninja Sombra";

        public override string Vestimenta => "Túnica negra y máscara";

        public override void Descripcion() => Console.WriteLine($"\t{Nombre}: \n" +
        $"\t\tVelocidad: {Velocidad} km/h\n" +
        $"\t\tResistencia: {Resistencia} puntos\n" +
        $"\t\tVestimenta: {Vestimenta}\n");
    }
}
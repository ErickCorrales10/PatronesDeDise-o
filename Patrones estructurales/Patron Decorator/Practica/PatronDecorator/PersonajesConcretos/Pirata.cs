namespace PatronDecorator
{
    public class Pirata : Personaje
    {
        public override double Velocidad => 60;

        public override double Resistencia => 88;

        public override string Nombre => "Capitán de los Mares";

        public override string Vestimenta => "Chaleco de cuero, pantalones anchos, camisa, botas altas, brújula y espada";

        public override void Descripcion() => Console.WriteLine($"\t{Nombre}: \n" +
        $"\t\tVelocidad: {Velocidad} km/h\n" +
        $"\t\tResistencia: {Resistencia} puntos\n" +
        $"\t\tVestimenta: {Vestimenta}\n");
    }
}
namespace PatronDecorator
{
    public class ZonaNevada : Decorador
    {
        public ZonaNevada(Personaje personaje) : base(personaje) {}

        public override double Velocidad => _personaje.Velocidad - 10;

        public override double Resistencia => _personaje.Resistencia - 15;

        public override string Nombre => _personaje.Nombre;

        public override string Vestimenta 
        {
            get 
            {
                if (_personaje is Ninja)
                    return $"{_personaje.Vestimenta}, abrigo de piel y botas de nieve";

                else if (_personaje is Samurai)
                    return $"{_personaje.Vestimenta}, capa de lana y pantalones térmicos";

                else if (_personaje is Pirata)
                    return $"{_personaje.Vestimenta}, abrigo de piel con gorro de lana";
                
                else if (_personaje is Demonio)
                    return $"{_personaje.Vestimenta}, además de un manto de piel grueso y botas";

                else if (_personaje is Mago)
                    return $"{_personaje.Vestimenta}, sombrero puntiagudo y botas para nieve";

                else
                    return _personaje.Vestimenta;
            }
        
        }

        public override void Descripcion()
        {
            Console.WriteLine($"\t{Nombre}: \n" +
                $"\t\tVelocidad: {Velocidad} km/h\n" +
                $"\t\tResistencia: {Resistencia} puntos\n" +
                $"\t\tVestimenta: {Vestimenta}\n");
        }

    }
}
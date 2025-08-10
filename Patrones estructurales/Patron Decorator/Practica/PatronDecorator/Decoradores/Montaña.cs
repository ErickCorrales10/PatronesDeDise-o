namespace PatronDecorator
{
    public class Montaña : Decorador
    {
        public Montaña(Personaje personaje) : base(personaje) {}

        public override double Velocidad => _personaje.Velocidad + 10;

        public override double Resistencia => _personaje.Resistencia + 15;

        public override string Nombre => _personaje.Nombre;

        public override string Vestimenta 
        {
            get 
            {
                if (_personaje is Ninja)
                    return $"Túnica ajustada, pantalones térmicos, pañuelo para cubrir el rostro y sandalias";

                else if (_personaje is Samurai)
                    return $"Armadura tradicional con refuerzos térmicos y katana";

                else if (_personaje is Pirata)
                    return $"Camisa de manga larga, botas altas, brújula y espada";
                
                else if (_personaje is Demonio)
                    return $"Armadura pesada, capa de cuero";

                else if (_personaje is Mago)
                    return $"Túnica de lana, capa con capucha y varita";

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
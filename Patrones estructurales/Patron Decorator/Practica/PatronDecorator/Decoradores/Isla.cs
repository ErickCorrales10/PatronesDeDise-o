namespace PatronDecorator
{
    public class Isla : Decorador
    {
        public Isla(Personaje personaje) : base(personaje) {}

        public override double Velocidad => _personaje.Velocidad + 5;

        public override double Resistencia => _personaje.Resistencia + 5;

        public override string Nombre => _personaje.Nombre;

        public override string Vestimenta 
        {
            get 
            {
                if (_personaje is Ninja)
                    return $"Túnica ligera, pantalones cortos, pañuelo para cubrir el rostro y sandalias";

                else if (_personaje is Samurai)
                    return $"Kimono de tela fresca, sombrero de paja y katana";

                else if (_personaje is Pirata)
                    return $"Camisa de manga corta, chaleco ligero, brújula y espada";
                
                else if (_personaje is Demonio)
                    return $"Túnica ligera, capa oscura";

                else if (_personaje is Mago)
                    return $"Túnica de seda, capa ligera y varita";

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
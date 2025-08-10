namespace PatronDecorator
{
    public class Desierto : Decorador
    {
        public Desierto(Personaje personaje) : base(personaje) {}

        public override double Velocidad => _personaje.Velocidad - 15;

        public override double Resistencia => _personaje.Resistencia - 20;

        public override string Nombre => _personaje.Nombre;

        public override string Vestimenta 
        {
            get 
            {
                if (_personaje is Ninja)
                    return $"Túnica ligera de color arena, pañuelo para cubrir el rostro y sandalias";

                else if (_personaje is Samurai)
                    return $"Kimono de tela ligera, sombrero de paja y katana";

                else if (_personaje is Pirata)
                    return $"Camisa de manga corta, pantalones cortos, brújula y espada";
                
                else if (_personaje is Demonio)
                    return $"Armadura ligera, capa oscura";

                else if (_personaje is Mago)
                    return $"Túnica transpirable, capa ligera y varita";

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
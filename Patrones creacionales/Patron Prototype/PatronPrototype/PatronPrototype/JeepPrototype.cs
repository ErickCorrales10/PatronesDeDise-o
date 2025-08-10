using System;

namespace PatronPrototipo
{
    public class JeepPrototype : AutoPrototype
    {
        public override AutoPrototype Clone()
        {
            return (JeepPrototype)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
            // y lo enviara a FocusPrototype
        }

        public override string VerAuto()
        {
            return $"Jeep {_modelo} color {_color}";
        }
    }
}
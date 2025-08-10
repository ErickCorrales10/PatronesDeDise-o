using System;

namespace PatronPrototipo
{
    public class Rv4Prototype : AutoPrototype
    {
        public override AutoPrototype Clone()
        {
            return (Rv4Prototype)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
            // y lo enviara a FocusPrototype
        }

        public override string VerAuto()
        {
            return $"Rv4 {_modelo} color {_color}";
        }
    }
}
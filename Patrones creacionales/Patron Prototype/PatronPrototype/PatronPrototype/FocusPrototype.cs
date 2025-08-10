using System;

namespace PatronPrototipo
{
    public class FocusPrototype : AutoPrototype
    {
        public override AutoPrototype Clone()
        {
            return (FocusPrototype)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
            // y lo enviara a FocusPrototype
        }

        public override string VerAuto()
        {
            return $"Focus {_modelo} color {_color}";
        }
    }
}
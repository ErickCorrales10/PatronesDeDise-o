using System;

namespace PatronPrototipo
{
    public abstract class AutoPrototype
    {
        protected string ?_color;
        protected string ?_modelo;

        public string Color {set => _color = value; }
        public string Modelo {set => _modelo = value; }

        public abstract AutoPrototype Clone();
        public abstract string VerAuto();
    }
}
namespace PatronDecorator
{
    public abstract class Personaje
    {
        public abstract double Velocidad { get; }
        public abstract double Resistencia { get; }
        public abstract string Nombre { get; }
        public abstract string Vestimenta { get; }

        public abstract void Descripcion();
    }
}
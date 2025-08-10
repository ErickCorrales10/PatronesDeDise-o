namespace PatronDecorator
{
    public abstract class Decorador : Personaje
    {
        protected Personaje _personaje;

        public Decorador(Personaje personaje)
        {
            _personaje = personaje;
        }

        public override string Nombre => _personaje.Nombre;

    }
}
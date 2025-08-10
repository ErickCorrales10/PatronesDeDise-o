namespace PatronDecorator
{
    public class Canela : AgregadoDecorator
    {
        public Canela(BebidaComponent bebida) : base(bebida) {}
        
        public override double Costo => _bebida.Costo + 3;

        public override string Descripcion => $"{_bebida.Descripcion}, Canela";
    }
}
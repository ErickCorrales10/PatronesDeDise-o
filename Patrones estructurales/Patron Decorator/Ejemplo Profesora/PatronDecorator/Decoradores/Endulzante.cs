namespace PatronDecorator
{
    public class Endulzante : AgregadoDecorator
    {
        public Endulzante(BebidaComponent bebida) : base(bebida) {}

        public override double Costo => _bebida.Costo + 10;

        public override string Descripcion => string.Format($"{_bebida.Descripcion}, Endulzante de coco");
    }
}
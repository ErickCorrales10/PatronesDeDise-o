using System;

namespace PatronPrototipoArticulo
{
    public abstract class Articulo
    {
        // Campos de la clase
        protected int _idArticulo;
        protected string _nombreArticulo = "";
        protected int _numeroCopias;

        // Propiedades de la clase
        public int IdArticulo { set => _idArticulo = value; get => _idArticulo; }
        public string NombreArticulo { set => _nombreArticulo = value; get =>  _nombreArticulo; }
        public int NumeroCopias { set => _numeroCopias = value; get => _numeroCopias; }
        
        // Metodos abstractos
        public abstract Articulo Clone();
        public abstract string VerInformacion();
    }
}

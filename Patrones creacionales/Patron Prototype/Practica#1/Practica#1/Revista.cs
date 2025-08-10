using System;

namespace PatronPrototipoArticulo
{
    class Revista : Articulo
    {
        public override Articulo Clone()
        {
            return (Revista)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
        }

        public override string VerInformacion() => $"Id del articulo: {_idArticulo}\nNombre de la revista: " +
        $"{_nombreArticulo}\nNúmero de copias: {_numeroCopias}\n";
    }
}

using System;

namespace PatronPrototipoArticulo
{
    class Periodico : Articulo
    {
        public override Articulo Clone()
        {
            return (Periodico)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
        }

        public override string VerInformacion() => $"Id del artículo: {_idArticulo}\nNombre del periódico: {_nombreArticulo}\n" +
        $"Número de copias: {_numeroCopias}\n";
    }
}

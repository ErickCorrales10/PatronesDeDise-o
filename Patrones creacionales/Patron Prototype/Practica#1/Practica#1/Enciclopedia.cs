using System;
using System.Collections.Generic;

namespace PatronPrototipoArticulo
{
    class Enciclopedia : Articulo
    {
        // Campos de la clase
        private string _isbn = "";
        private string _editorial = "";
        private string _anioPublicacion = "";

        // Propiedades de la clase
        public string ISBN { get => _isbn; set => _isbn = value; }
        public string Editorial { get => _editorial; set => _editorial = value; }
        public string AnioPublicacion { get => _anioPublicacion; set => _anioPublicacion = value; }

        public override Articulo Clone()
        {
            return (Enciclopedia)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
        }

        public override string VerInformacion() => $"Id del articulo: {_idArticulo}\nNombre de la enciclopedia: " +
        $"{_nombreArticulo}\nISBN: {_isbn}\nEditorial: {_editorial}\nAño de publicación: {_anioPublicacion}\n" +
        $"Número de copias: {_numeroCopias}\n";
    }
}

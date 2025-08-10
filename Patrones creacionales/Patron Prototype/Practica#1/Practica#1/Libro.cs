using System;

namespace PatronPrototipoArticulo
{
    class Libro : Articulo
    {
        // Campos de la clase
        private string _isbn = "";
        private string _editorial = "";
        private string _anioPublicacion = "";

        // Propiedades de la clase
        public string ISBN {set => _isbn = value; get => _isbn; }
        public string Editorial {set => _editorial = value; get => _editorial; }
        public string AnioPublicacion {set => _anioPublicacion = value; get => _anioPublicacion; }

        public override Articulo Clone()
        {
            return (Libro)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
        }

        public override string VerInformacion() => $"Id del articulo: {_idArticulo}\nNombre del libro: " +
            $"{_nombreArticulo}\nISBN: {_isbn}\nEditorial: {_editorial}\nAño de publicación: {_anioPublicacion}\n" +
            $"Número de copias: {_numeroCopias}\n";        
    }
}

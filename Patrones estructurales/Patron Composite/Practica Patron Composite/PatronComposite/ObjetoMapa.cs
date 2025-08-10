using System;
using System.Collections.Generic;

namespace PatronComposite
{
    // Clase para crear los objetos del mapa
    public class ObjetoMapa : IElementoMapa
    {
        // Campos del objeto
        private string _nombre;
        private string _tipo;
        private int _posicionX;
        private int _posicionY;

        // Constructor del objeto
        public ObjetoMapa(string nombre, string tipo, int posicionX, int pos)
        {
            this._nombre = nombre;
            this._tipo = tipo;
            this._posicionX = posicionX;
            this._posicionY = pos;
        }

        // Método para mostrar la posición donde se dibuja el objeto en el mapa
        public void Dibujar() => Console.WriteLine($"\tDibujando {_tipo} {_nombre} en " +
            $"({_posicionX}, {_posicionY})");

        // Método para actualizar el componente en el mapa
        public void Actualizar() => Console.WriteLine($"\t{_nombre} está actualizando su estado...");
    
        // Método para mostrar los detalles del componente
        public void MostrarDetalles() => Console.WriteLine($"\t{_nombre} es de tipo {_tipo} en la posición " +
        $"({_posicionX}, {_posicionY})");
    }
}
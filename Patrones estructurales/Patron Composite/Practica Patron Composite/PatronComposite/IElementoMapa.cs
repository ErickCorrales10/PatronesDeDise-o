using System;
using System.Collections.Generic;

namespace PatronComposite
{
    // Definición de la interfaz para todos los elementos del mapa.
    public interface IElementoMapa 
    {
        // Método para dibujar el elemento en el mapa.
        void Dibujar();
        // Método para actualizar el estado del elemento.
        void Actualizar();
        // Método para mostrar detalles del elemento.
        void MostrarDetalles();
    }
}
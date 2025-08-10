using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosAbstractos
{
    // Clase abstracta que representa una habilidad en el juego
    public abstract class Habilidad
    {
        // Método abstracto para obtener el nombre de la habilidad
        public abstract string NombreHabilidad();

        // Método abstracto para obtener la descripción de la habilidad
        public abstract string Descripcion();

        // Método abstracto para obtener el poder de la habilidad
        public abstract int Poder();
    }
}

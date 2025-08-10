using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosAbstractos
{
    // Clase abstracta que representa una armadura en el juego
    public abstract class Armadura
    {
        // Método abstracto que devuelve el nombre de la armadura.
        public abstract string NombreArmadura();

        // Método abstracto que devuelve el nivel de defensa de la armadura.
        public abstract int Defensa();

        // Método abstracto que devuelve la durabilidad de la armadura.
        public abstract int Durabilidad();

        // Método abstracto que indica el nivel requerido para equipar la armadura.        
        public abstract int NivelRequerido();

        // Método abstracto que proporciona una descripción general de la armadura.
        public abstract string Descripcion();
    }
}

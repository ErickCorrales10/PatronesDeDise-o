using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosAbstractos
{
    // Clase abstracta que define una interfaz para las armas.
    public abstract class Arma
    {
        // Método abstracto que devuelve el nombre del arma.
        public abstract string NombreArma { get; }

        // Método abstracto que devuelve el daño que causa el arma.        
        public abstract int DañoArma { get; }

        // Método abstracto que describe una habilidad especial del arma.        
        public abstract string HabilidadArma { get; }

        // Método abstracto que proporciona una descripción general del arma.
        public abstract string Descripcion {  get; }
    }

}

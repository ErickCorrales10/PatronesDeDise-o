using System;
using System.Collections.Generic;

namespace AbstractFactory.ProductosAbstractos
{
    // Clase abstracta que define una interfaz para las armas.
    public abstract class Arma
    {
        // Método abstracto que devuelve el nombre del arma.
        public abstract string NombreArma();

        // Método abstracto que devuelve el daño que causa el arma.        
        public abstract int DañoArma();

        // Método abstracto que describe una habilidad especial del arma.        
        public abstract string HabilidadArma();

        // Método abstracto que proporciona una descripción general del arma.
        public abstract string Descripcion();
    }
}
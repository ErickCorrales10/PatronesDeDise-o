using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class CascoVisor : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Casco Visor";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 15;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 25;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 1;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Casco con visor de alta tecnología que mejora " +
        "la visión del usuario en situaciones de baja visibilidad y proporciona protección básica para la cabeza.";
    }
}
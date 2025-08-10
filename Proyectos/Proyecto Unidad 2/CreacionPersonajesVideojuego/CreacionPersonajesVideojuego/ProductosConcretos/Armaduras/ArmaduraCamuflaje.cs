using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class ArmaduraCamuflaje : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Armadura De Camuflaje";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 30;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 50;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 1;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Armadura ligera que permite al usuario moverse con sigilo y volverse menos visible en entornos naturales.";
    }
}

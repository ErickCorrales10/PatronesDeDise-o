using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class ArmaduraEnergia : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Armadura De Energia";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 50;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 80;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 7;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Armadura avanzada que genera un campo de energía para absorber el impacto de los ataques y mejorar la resistencia general.";
    }
}

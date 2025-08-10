using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class ChalecoAntibalas : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Chaleco Antibalas";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 40;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 60;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 6;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Chaleco pesado diseñado para detener balas y otros proyectiles. Ideal para combates en entornos urbanos o contra armas de fuego.";
    }
}
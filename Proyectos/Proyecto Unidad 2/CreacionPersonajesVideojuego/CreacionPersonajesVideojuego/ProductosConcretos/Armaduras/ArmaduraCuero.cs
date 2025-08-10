using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class ArmaduraCuero : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Armadura De Cuero";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 20;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 40;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 1;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Una armadura básica hecha de cuero resistente. Ofrece protección ligera y flexibilidad para movimientos ágiles.";
    }
}

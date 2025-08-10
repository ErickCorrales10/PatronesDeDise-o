using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class EscudoRedondo : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Escudo Redondo";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 35;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 70;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 4;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Escudo de metal redondo que ofrece una gran capacidad defensiva, especialmente contra ataques cuerpo a cuerpo.";
    }
}

using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class TrajeTactico : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Traje Táctico";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 45;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 65;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 8;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Traje completo que combina protección con flexibilidad, ideal para operaciones militares y tácticas modernas, equipado con varias utilidades y resistencia al daño físico.";
    }
}


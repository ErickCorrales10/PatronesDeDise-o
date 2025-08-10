using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class Revolver : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Revolver";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 30;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Tiro Letal (disparo preciso con una alta probabilidad de causar un golpe crítico)";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma clásica de fuego con gran poder de penetración. Aunque su capacidad de munición es limitada, causa un daño considerable con cada disparo.";
    }
}

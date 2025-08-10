using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class PistolaSemiautomatica : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Pistola Semiautomática";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 20;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Fuego Rápido (dispara una ráfaga de balas en rápida sucesión, aumentando el daño en un corto período)";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma de fuego moderna que combina velocidad y precisión. Es ideal para combates a corta y media distancia.";
    }
}
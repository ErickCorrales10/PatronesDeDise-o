using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class Arco : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Arco";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 25;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Tiro Preciso (incrementa la precisión y el alcance del disparo)";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma clásica de largo alcance. Utiliza flechas que pueden penetrar armaduras ligeras y es ideal para ataques sigilosos a distancia.";
    }
}
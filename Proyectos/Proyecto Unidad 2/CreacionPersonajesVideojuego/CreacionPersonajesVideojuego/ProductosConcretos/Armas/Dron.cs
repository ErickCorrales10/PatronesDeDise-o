using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class Dron : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Dron";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 15;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Ataque Aéreo (el dron lanza una serie de ataques rápidos desde el aire, evitando el combate directo)";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un dispositivo autónomo que ataca a enemigos desde el aire. Ideal para obtener una ventaja táctica sin exponer al usuario al peligro.";
    }
}

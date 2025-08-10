using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class ArmaLaser : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Pistola Láser";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 40;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Charged Shot - Permite cargar un disparo que inflige el doble de daño.";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma futurista que dispara rayos láser. Ofrece alta precisión y daño," +
        " ideal para guerreros que luchan a distancia.";

    }
}

using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class Katana : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Katana";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 20;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Corte - Una técnica que permite al portador desenvainar la katana y atacar en un solo movimiento rápido.";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Una espada japonesa de hoja curva, conocida por su afilado" +
        " corte y su diseño elegante. La katana es ideal para guerreros que valoran la velocidad y la precisión, " +
        "permitiendo ataques rápidos y letales.";
    }
}

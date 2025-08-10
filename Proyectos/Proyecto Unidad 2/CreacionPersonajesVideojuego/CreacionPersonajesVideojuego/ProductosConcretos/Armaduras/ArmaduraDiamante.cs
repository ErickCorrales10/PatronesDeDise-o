using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreacionPersonajesVideojuego.ProductosAbstractos;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    public class ArmaduraDiamante : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Armadura De Diamante";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 50;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 200;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 10;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Una armadura forjada a partir de diamantes pulidos, " +
        "que brilla intensamente y refleja la luz. Ofrece una defensa excepcional contra ataques físicos" +
        " y mágicos, convirtiéndola en una de las mejores armaduras del juego. Su resistencia y durabilidad" +
        " son insuperables, lo que la convierte en la elección perfecta para los guerreros más poderosos que" +
        " buscan la máxima protección sin comprometer su estilo.";
    }
}

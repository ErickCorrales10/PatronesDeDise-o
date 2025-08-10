using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class ArmaDeFuego : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "ShotGun";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 30;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Blast - Dispara una salva que inflige daño a todos los enemigos en un área cercana.";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma de fuego de corto alcance que dispara múltiples proyectiles." +
        " Efectiva en combates cercanos, causando daño masivo a varios enemigos.";
    }
}

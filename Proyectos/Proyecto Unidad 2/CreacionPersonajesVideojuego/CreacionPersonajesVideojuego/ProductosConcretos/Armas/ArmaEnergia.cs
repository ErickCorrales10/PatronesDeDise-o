using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class ArmaEnergia : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Arma de Energia";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 45;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Sobrecarga (dispara un rayo de energía concentrada que causa daño masivo en un solo golpe)";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma avanzada que dispara ráfagas de energía concentrada. Eficaz contra armaduras tecnológicas y enemigos grandes.";
    }
}
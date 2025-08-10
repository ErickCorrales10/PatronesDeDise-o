using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Armas
{
    // Clase concreta que hereda de Arma y representa un tipo de arma
    public class Hacha : Arma
    {
        // Sobrescribe el método para devolver el nombre del arma
        public override string NombreArma => "Hacha";

        // Sobrescribe el método para devolver el daño que causa el arma
        public override int DañoArma => 35;

        // Sobrescribe el método para devolver la habilidad especial del arma
        public override string HabilidadArma => "Golpe Feroz (causa un daño devastador al enemigo, con alta probabilidad de derribar o incapacitar)";

        // Sobrescribe el método para proporcionar una descripción del arma
        public override string Descripcion => "Un arma cuerpo a cuerpo pesada, ideal para combates cercanos. Causa un gran daño físico y es eficaz contra enemigos con poca armadura.";
    }
}
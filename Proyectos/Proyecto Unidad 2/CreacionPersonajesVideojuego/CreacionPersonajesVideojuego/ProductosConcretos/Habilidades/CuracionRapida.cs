using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Habilidades
{
    // Clase concreta que hereda de Habilidad y representa una habilidad específica
    public class CuracionRapida : Habilidad
    {
        // Sobrescribe el método para devolver el nombre de la habilidad
        public override string NombreHabilidad() => "Curación Rápida";

        // Sobrescribe el método para devolver la descripción de la habilidad
        public override string Descripcion() => "Una habilidad que permite al jugador " +
        " recuperar salud rápidamente.";

        // Sobrescribe el método para devolver el poder de la habilidad
        public override int Poder() => 50;

    }
}

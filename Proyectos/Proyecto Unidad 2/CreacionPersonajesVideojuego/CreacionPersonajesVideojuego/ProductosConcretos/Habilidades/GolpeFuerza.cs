using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Habilidades
{
    // Clase concreta que hereda de Habilidad y representa una habilidad específica
    public class GolpeFuerza : Habilidad
    {
        // Sobrescribe el método para devolver el nombre de la habilidad
        public override string NombreHabilidad() => "Golpe de Fuerza";

        // Sobrescribe el método para devolver la descripción de la habilidad
        public override string Descripcion() => "Un ataque contundente y poderoso que causa " +
        "un daño masivo en un solo golpe. Puede derribar enemigos o romper defensas, ideal para personajes con gran fuerza física o equipados con armas pesadas.";

        // Sobrescribe el método para devolver el poder de la habilidad
        public override int Poder() => 60;

    }
}

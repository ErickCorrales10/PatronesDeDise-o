using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Habilidades
{
    // Clase concreta que hereda de Habilidad y representa una habilidad específica
    public class EstocadaRapida : Habilidad
    {
        // Sobrescribe el método para devolver el nombre de la habilidad
        public override string NombreHabilidad() => "Estocada Rápida";

        // Sobrescribe el método para devolver la descripción de la habilidad
        public override string Descripcion() => "Permite al personaje realizar un ataque veloz y preciso con armas punzantes, infligiendo daño rápido al enemigo antes de que pueda reaccionar. Ideal para personajes ágiles en combates cercanos.";

        // Sobrescribe el método para devolver el poder de la habilidad
        public override int Poder() => 40;

    }
}
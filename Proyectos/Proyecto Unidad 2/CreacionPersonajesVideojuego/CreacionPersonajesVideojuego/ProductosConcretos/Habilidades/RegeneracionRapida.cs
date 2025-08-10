using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.ProductosConcretos.Habilidades
{
    // Clase concreta que hereda de Habilidad y representa una habilidad específica
    public class RegeneracionRapida : Habilidad
    {
        // Sobrescribe el método para devolver el nombre de la habilidad
        public override string NombreHabilidad() => "Regeneración Rápida";

        // Sobrescribe el método para devolver la descripción de la habilidad
        public override string Descripcion() => "El personaje activa su capacidad de curación " +
        "acelerada, recuperando una gran cantidad de salud en poco tiempo. Es particularmente útil en situaciones críticas para mantenerse en combate.";

        // Sobrescribe el método para devolver el poder de la habilidad
        public override int Poder() => 50;

    }
}
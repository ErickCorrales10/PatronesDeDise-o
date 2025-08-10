using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase LibroCondolencias que extiende de DecoradorActividad
    // Añade un costo y una descripción adicional para el libro de condolencias en el evento.
    public class LibroCondolencias : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public LibroCondolencias(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $2000 al costo del componente original
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $2000 por el libro de condolencias
                return _componente.Costo + 2000;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión del libro de condolencias personalizado por $2000
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Libro de condolencias personalizado  - $2000");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase EfectosEspeciales que extiende de DecoradorActividad
    // Añade un costo y una descripción adicional para los efectos especiales en el evento.
    public class EfectosEspeciales : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public EfectosEspeciales(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $4000 al costo del componente original
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $4000 por los efectos especiales
                return _componente.Costo + 4000;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión de los efectos especiales por $4000
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Efectos especiales (luces, fuegos artificiales)  - $4000\n");
    }
}

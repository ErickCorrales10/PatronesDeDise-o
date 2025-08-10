using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase ArreglosFloralesAdicionales que extiende de DecoradorActividad
    // Añade un costo y descripción adicional para los arreglos florales adicionales.
    public class ArreglosFloralesAdicionales : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public ArreglosFloralesAdicionales(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $3000 al costo del componente original
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $3000 por los arreglos florales
                return _componente.Costo + 3000;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión de los arreglos florales adicionales por $3000
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Arreglos florales adicionales - $3000");
    }
}

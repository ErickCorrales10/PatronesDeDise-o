using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase IluminacionDecorativa que extiende de DecoradorActividad
    // Añade un costo y una descripción adicional para la iluminación decorativa especial en el evento.
    public class IluminacionDecorativa : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public IluminacionDecorativa(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $2500 al costo del componente original
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $2500 por la iluminación decorativa
                return _componente.Costo + 2500;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión de la iluminación decorativa por $2500
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Iluminación decorativa especial - $2500\n");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase DecoracionFloralPremium que extiende de DecoradorActividad
    // Añade un costo y una descripción adicional para la decoración floral premium.
    public class DecoracionFloralPremium : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public DecoracionFloralPremium(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $2000 al costo del componente original
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $2000 por la decoración floral premium
                return _componente.Costo + 2000;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión de la decoración floral premium por $2000
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Decoración floral premium  - $2000\n");
    }
}

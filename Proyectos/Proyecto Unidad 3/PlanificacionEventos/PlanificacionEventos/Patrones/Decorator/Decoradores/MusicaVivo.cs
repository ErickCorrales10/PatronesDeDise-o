using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase MusicaVivo que extiende de DecoradorActividad
    // Añade un costo y una descripción adicional para la música en vivo en el evento, ya sea orquesta, DJ o banda.
    public class MusicaVivo : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public MusicaVivo(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $4000 por la música en vivo (orquesta, DJ o banda)
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $4000 por la música en vivo
                return _componente.Costo + 4000;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión de música en vivo (orquesta, DJ o banda) por $4000
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Música en vivo (orquesta, DJ o banda)  - $4000\n");
    }
}

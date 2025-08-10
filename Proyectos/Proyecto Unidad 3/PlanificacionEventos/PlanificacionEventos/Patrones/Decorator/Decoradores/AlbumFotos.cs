using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase AlbumFotos que extiende de DecoradorActividad
    // Agrega una funcionalidad adicional al componente decorado: un álbum de fotos.
    public class AlbumFotos : DecoradorActividad
    {
        // Constructor que pasa el componente a decorar al constructor base
        public AlbumFotos(IComponente componente) : base(componente) { }

        // Propiedad Costo que sobrescribe la implementación del componente decorado
        // Suma un costo fijo de $1500 al costo del componente original
        public override decimal Costo
        {
            get
            {
                // El costo es el costo del componente base más $1500
                return _componente.Costo + 1500;
            }

            set
            {
                // La propiedad 'set' está vacía porque no necesitamos modificar el costo directamente
            }
        }

        // Propiedad Descripcion que sobrescribe la descripción del componente decorado
        // Añade una línea adicional que indica la inclusión de un álbum de fotos por $1500
        public override string Descripcion => string.Format($"{_componente.Descripcion} \n\t\t\t\t\t\t\t\t\t- Album de fotos - $1500");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Define las operaciones básicas que todos los componentes deben implementar.
    public interface IComponente
    {
        // Nombre del componente
        string Nombre { get; set; }

        // Método para agregar un subcomponente (por ejemplo, agregar una actividad a un evento)
        void Agregar(IComponente componente);

        // Método para eliminar un subcomponente
        void Eliminar(IComponente componente);

        // Propiedad para representar el costo
        decimal Costo { get; set; }

        // Propiedad para representar la descripción
        string Descripcion { get; }

        void MostrarDetalles();
    }
}

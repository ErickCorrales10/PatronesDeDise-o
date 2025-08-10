using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    /// Representa un producto que puede ser utilizado en la planificación de eventos
    public class Producto
    {
        // Propiedades del producto
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioTotal => Precio * Cantidad;
    }
}

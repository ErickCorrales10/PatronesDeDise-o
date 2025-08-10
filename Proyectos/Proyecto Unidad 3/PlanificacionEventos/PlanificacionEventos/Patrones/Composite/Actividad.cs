using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase Actividad que implementa la interfaz IComponente, parte del patrón Composite
    public class Actividad : IComponente
    {
        // Lista que guarda subactividades (componentes secundarios) de la actividad
        private List<IComponente> _subActividades = new List<IComponente>();


        public int esUnaActividad;
        private string _descripcion;
        public decimal _costoBase;

        // Propiedad para el nombre de la actividad o subactividad
        public string Nombre { get; set; }

        // Propiedad para calcular el costo total, incluyendo el costo de las subactividades
        public decimal Costo 
        {
            get
            {
                decimal costobase = _costoBase;

                foreach (var subactividad in _subActividades)
                    costobase += subactividad.Costo;

                return costobase;
            }
            set
            {
            }
        }

        // Propiedad para obtener la descripción, que varía si es una actividad principal o una subactividad
        public string Descripcion
        {
            get
            {
                if (esUnaActividad == 1)
                {
                    _descripcion = $"\n\n\t\t\t\t\t\t{Nombre} - ${_costoBase}\n";
                    foreach (var actividad in _subActividades)
                        _descripcion += actividad.Descripcion;
                }

                else if (esUnaActividad == 0)
                    _descripcion = $"\n\t\t\t\t\t\t\t- {Nombre} - ${_costoBase}";

                return _descripcion;
            }
        }

        // Constructor para inicializar una actividad con su nombre, costo y tipo (principal o subactividad)
        public Actividad(string nombre, decimal costo, int esUnaActividad)
        {
            Nombre = nombre;
            _costoBase = costo;
            this.esUnaActividad = esUnaActividad;
        }

        // Método para agregar una subactividad (componente) a la actividad
        public void Agregar(IComponente componente) => _subActividades.Add(componente);

        // Método para eliminar una subactividad (componente) de la actividad
        public void Eliminar(IComponente componente) => _subActividades.Remove(componente);

        // Método para mostrar detalles de la actividad, incluyendo su costo total
        public void MostrarDetalles()
        {
            Console.WriteLine($"El precio real de {Nombre} es: {Costo}");
        }
    }
}

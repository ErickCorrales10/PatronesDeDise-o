using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // La clase evento imlementa la interfaz IComponente y representa el conjunto de actividades
    // que  componen el evento.
    public class Evento : IComponente
    {
        // Campos de la clase
        private List<IComponente> _actividades = new List<IComponente>();
        private string _descripcion;
        private decimal costoTotal;
        private decimal costoManual;

        public string Nombre {  get; set; }

        // Constructor que asigna el nombre del evento
        public Evento(string nombre) => Nombre = nombre;

        // Método para agregar una actividad al evento
        public void Agregar(IComponente componente) => _actividades.Add(componente);

        // Método para eliminar una actividad del evento
        public void Eliminar(IComponente componente) => _actividades.Remove(componente);

        // Propiedad para calcular el costo total del evento, sumando el costo de las actividades
        public decimal Costo
        {
            get
            {
                costoTotal = costoManual;

                // Suma los costos de todas las actividades asociadas al evento
                foreach (var actividad in _actividades)
                    costoTotal += actividad.Costo;

                return costoTotal;
            }
            set
            {
                costoTotal += value;
            }
        }

        // Propiedad para obtener la descripción del evento, incluyendo sus actividades
        public string Descripcion
        {
            get
            {
                _descripcion = $"Este evento {Nombre} contiene las siguientes actividades:\n";

                // Agrega las descripciones de todas las actividades
                foreach (var actividad in _actividades)
                     _descripcion += actividad.Descripcion;

                return _descripcion;
            }
        }

        // Método para mostrar los detalles de todas las actividades asociadas al evento
        public void MostrarDetalles()
        {
            foreach (var actividad in _actividades)
                actividad.MostrarDetalles();
        }

        // Método para incrementar el costo manual del evento
        public void IncrementarCosto(decimal valor)
        {
            costoManual += valor;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanificacionEventos
{
    // Clase abstracta DecoradorActividad que implementa la interfaz IComponente
    // Sirve como clase base para los decoradores que añaden funcionalidades a las actividades
    public abstract class DecoradorActividad : IComponente
    {
        // El componente que se va a decorar (en este caso, una actividad o evento)
        protected IComponente _componente;

        // Propiedad para el nombre de la actividad decorada
        public string Nombre { get; set; }

        // Propiedades abstractas que deben ser implementadas por las clases concretas del decorador
        public abstract decimal Costo { get; set; }  // Define el costo total incluyendo la actividad decorada
        public abstract string Descripcion { get; }  // Define la descripción de la actividad decorada

        // Constructor que recibe el componente que será decorado
        public DecoradorActividad(IComponente componente) => _componente = componente;

        // Métodos para agregar un subcomponente al componente decorado
        public void Agregar(IComponente componente) => _componente.Agregar(componente);

        // Método para eliminar un subcomponente del componente decorado
        public void Eliminar(IComponente componente) => _componente.Eliminar(componente);

        // Método virtual para mostrar los detalles del componente decorado
        // Puede ser sobreescrito por los decoradores concretos
        public virtual void MostrarDetalles() => _componente.MostrarDetalles();
    }
}

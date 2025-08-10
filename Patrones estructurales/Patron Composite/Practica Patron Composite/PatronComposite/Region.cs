using System;
using System.Collections.Generic;

namespace PatronComposite
{
    // Clase Region que implementa la interfaz IElementoMapa.
    // Esta clase sirve como el composite del programa ya que
    // puede contener tanto objetos individuales como otras subregiones que implementen
    // la interfaz IElementoMapa.
    public class Region : IElementoMapa
    {
        // Campos de la clase
        private string _nombre;
        private List<IElementoMapa> _elementos = new List<IElementoMapa>();

        // Constructor de la clase Region que recibe el nombre de la región
        public Region(string nombre) => _nombre = nombre;

        // Método para agregar un elemento a la región
        public void AgregarElemento(IElementoMapa elemento) => _elementos.Add(elemento);
        
        // Método para eliminar un elemento de la región.
        public void EliminarElemento(IElementoMapa elemento) => _elementos.Remove(elemento);

        // Método para dibujar la región y sus elementos
        public void Dibujar()
        {
            Console.WriteLine($"Dibujando región: {_nombre}");
            foreach (var elemento in _elementos)
            {
                Console.Write("\t"); // Indenta la salida para los elementos hijos
                elemento.Dibujar(); // Llama al método Dibujar de cada elemento, que puede ser una hoja o una subregión
            }
        }

        // Método para actualizar la región y sus elementos
        public void Actualizar()
        {  
            Console.WriteLine($"Actualizando región: {_nombre}");
            foreach (var elemento in _elementos)
            {
                Console.Write("\t"); // Indenta la salida para los elementos hijos
                elemento.Actualizar(); // Llama al método Actualizar de cada elemento, actualizando su estado
            }
        }

        // Método para mostrar los detalles de la región y sus elementos.
        public void MostrarDetalles()
        {
            Console.WriteLine($"{_nombre} contiene los siguientes elementos:");
            foreach (var elemento in _elementos)
            {
                Console.Write("\t"); // Indenta la salida para los elementos hijos
                elemento.MostrarDetalles(); // Llama al método MostrarDetalles de cada elemento
            }
        }
    }    
}
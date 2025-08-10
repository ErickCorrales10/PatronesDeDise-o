using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego
{
    // Clase abstracta que representa un tipo de raza para los personajes
    //Este patrón se utiliza para crear nuevos objetos copiando una instancia existente en lugar
    //de crear nuevos objetos desde cero(con un constructor). 
    public abstract class TipoRaza
    {
        // Campos protegidos, accesibles solo desde la clase base y sus derivadas
        protected string _nombreTipoRaza = "";
        protected string _nombrePersonaje = "";

        // Propiedad pública para acceder o modificar el nombre del tipo de raza
        public string NombreTipoRaza { set => _nombreTipoRaza = value; get => _nombreTipoRaza; }
        
        // Propiedad pública para acceder o modificar el nombre del personaje
        public string NombrePersonaje { set => _nombrePersonaje = value; get => _nombrePersonaje; }

        // Metodos abstractos

        // Método abstracto para clonar una instancia de la raza, debe ser implementado en las clases derivadas
        public abstract TipoRaza Clone();  


        // Método abstracto para obtener información de la raza, debe ser implementado en las clases derivadas
        public abstract string VerInformacion();
    }
}

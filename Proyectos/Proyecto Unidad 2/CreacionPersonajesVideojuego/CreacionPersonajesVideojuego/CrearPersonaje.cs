using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego
{
    // Clase CrearPersonaje que utiliza el patrón Abstract Factory para crear un personaje con arma, armadura y habilidad
    public class CrearPersonaje
    {
        // Variables privadas que almacenan las instancias de Arma, Armadura y Habilidad creadas por la fábrica
        private Arma _arma;
        private Armadura _armadura;
        private Habilidad _habilidad;
        private string _nombrePersonaje;
        private string _edadPersonaje;
        private string _tamanioPersonaje;
        private string _raza;

        public Arma Arma { get { return _arma; } }
        public Armadura Armadura { get { return _armadura; } }
        public Habilidad Habilidad { get { return _habilidad; } }
        public string NombrePersonaje { get { return _nombrePersonaje; } }
        public string EdadPersonaje { get { return _edadPersonaje; } }
        public string TamanioPersonaje { get { return _tamanioPersonaje; } }
        public string Raza { get { return _raza; } }

        // Constructor que recibe una interfaz de fábrica (IFabricaPersonaje) y usa sus métodos para crear las partes del personaje
        public CrearPersonaje(IFabricaPersonajes fabrica, string nombre, string edad, string tamanio, string raza, string arma, string armadura, string habilidad)
        {
            // Utiliza la fábrica pasada como argumento para crear un arma, armadura y habilidad
            _arma = fabrica.CrearArma(arma);
            _armadura = fabrica.CrearArmadura(armadura);
            _habilidad = fabrica.CrearHabilidad(habilidad);
            _nombrePersonaje = nombre;
            _edadPersonaje = edad;
            _raza = raza;
            _tamanioPersonaje = tamanio;
        }

    }
}

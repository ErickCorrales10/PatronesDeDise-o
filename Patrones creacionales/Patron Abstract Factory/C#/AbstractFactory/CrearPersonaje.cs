using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;

namespace AbstractFactory
{
    // Clase CrearPersonaje que utiliza el patrón Abstract Factory para crear un personaje con arma, armadura y habilidad
    class CrearPersonaje
    {
        // Variables privadas que almacenan las instancias de Arma, Armadura y Habilidad creadas por la fábrica
        private Arma _arma;
        private Armadura _armadura;
        private Habilidad _habilidad;

        // Constructor que recibe una interfaz de fábrica (IFabricaPersonaje) y usa sus métodos para crear las partes del personaje
        public CrearPersonaje(IFabricaPersonaje fabrica)
        {
            // Utiliza la fábrica pasada como argumento para crear un arma, armadura y habilidad
            _arma = fabrica.CrearArma();
            _armadura = fabrica.CrearArmadura();
            _habilidad = fabrica.CrearHabilidad();
        }

        // Método que muestra las características del personaje en la consola
        public void MostrarPersonaje()
        {
            // Muestra la información del arma usando los métodos de la clase Arma
            Console.WriteLine(
            "\n\t\tArma\n\n" +
            $"Nombre del arma: {_arma.NombreArma()}\n" +
            $"Daño causado: {_arma.DañoArma()}\n" +
            $"Habilidad del arma: {_arma.HabilidadArma()}\n" +
            $"Descripción del arma: {_arma.Descripcion()}\n"
            );

            // Muestra la información de la armadura usando los métodos de la clase Armadura
            Console.WriteLine(
            "\n\t\tArmadura\n\n" +
            $"Nombre de la armadura: {_armadura.NombreArmadura()}\n" +
            $"Defensa de la armadura: {_armadura.Defensa()}\n" +
            $"Durabilidad de la armadura: {_armadura.Durabilidad()}\n" +
            $"Nivel requerido para obtener la armadura: {_armadura.NivelRequerido()}\n" +
            $"Descripción de la armadura: {_armadura.Descripcion()}\n"
            );

            // Muestra la información de la habilidad usando los métodos de la clase Habilidad
            Console.WriteLine(
            "\n\t\tHabilidad\n\n" +
            $"Nombre de su habilidad: {_habilidad.NombreHabilidad()}\n" +
            $"Poder de daño: {_habilidad.Poder()}\n" +
            $"Descripción de la habilidad: {_habilidad.Descripcion()}\n"
            );
        }
    }
}
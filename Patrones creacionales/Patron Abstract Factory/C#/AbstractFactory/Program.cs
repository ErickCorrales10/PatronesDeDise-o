using System;
using System.Collections.Generic;
using AbstractFactory.FabricasConcretas;

namespace AbstractFactory
{
    // Clase principal del programa que inicia la ejecución
    public class Program
    {
        // Método principal que se ejecuta al iniciar el programa
        public static void Main(string[] args)
        {
            Console.Clear(); // Limpia la consola para una mejor visualización

            Console.WriteLine("\n\t\tCreando un Personaje Moderno...");
            IFabricaPersonaje fabricaModerna = new FabricaPersonajeModerno(); // Se crea una instancia de la fábrica de personajes modernos
            CrearPersonaje personajeModerno = new CrearPersonaje(fabricaModerna); // Se crea un personaje utilizando la fábrica moderna
            personajeModerno.MostrarPersonaje(); // Se muestran los detalles del personaje creado
            Console.ReadKey(); // Esperar a que se presione una tecla
            Console.Clear(); // Limpiar una tecla

            Console.WriteLine("\n\n\t\tCreando un Personaje Medieval...");
            IFabricaPersonaje fabricaMedieval = new FabricaPersonajeMedieval(); // Se crea una instancia de la fábrica de personajes medievales
            CrearPersonaje personajeMedieval = new CrearPersonaje(fabricaMedieval);  // Se crea un personaje utilizando la fábrica medieval
            personajeMedieval.MostrarPersonaje(); // Se muestran los detalles del personaje creado
            Console.ReadKey(); // Esperar a que se presione una tecla
            Console.Clear(); // Limpiar una tecla

            Console.WriteLine("\n\n\t\tCreando un Personaje Futurista...");
            IFabricaPersonaje fabricaFuturista = new FabricaPersonajeFuturista();  // Se crea una instancia de la fábrica de personajes futuristas
            CrearPersonaje personajeFuturista = new CrearPersonaje(fabricaFuturista); // Se crea un personaje utilizando la fábrica futurista
            personajeFuturista.MostrarPersonaje(); // Se muestran los detalles del personaje creado
            Console.ReadKey(); // Esperar a que se presione una tecla

        }
    }
}
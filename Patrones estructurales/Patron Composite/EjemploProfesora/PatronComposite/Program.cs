using System;
using System.Collections.Generic;

namespace PatronComposite
{
    class Program
    {//cliente

        static void Main(string[] args)
        {
            Componente root = new Directorio("raiz"); //directorio raiz del tipo componente llamao root
            
            // Creamos 5 archivos con (nombre , tamaño)
            Componente archivo_1 = new Archivo("archivo1.txt", 10);
            Componente archivo_2 = new Archivo("archivo1.txt", 20);
            Componente archivo_3 = new Archivo("archivo1.txt", 50);
            Componente archivo_4 = new Archivo("archivo1.txt", 100);
            Componente archivo_5 = new Archivo("archivo1.txt", 2000);

            // Creamos 3 directorios
            Componente dir_1 = new Directorio("dir1");
            Componente dir_2 = new Directorio("dir2");
            Componente dir_3 = new Directorio("dir3");
            
            // Composición del sistema de archivo, creamos hijos
            dir_1.AgregarHijo(archivo_1);
            dir_2.AgregarHijo(archivo_2);
            dir_3.AgregarHijo(archivo_3);
            dir_3.AgregarHijo(archivo_4);
            dir_1.AgregarHijo(dir_3);

            // Directorios raiz agregamos a directorio 1, despues a directorio 2 y por ultimo
            root.AgregarHijo(dir_1);
            root.AgregarHijo(dir_2);
            root.AgregarHijo(archivo_5);

            // Visualizamos en pantalla el tamaño de cada archivo
            Console.WriteLine($"El tamaño del directorio {root.Nombre} es {root.ObtenerTamanio}");
            Console.WriteLine($"El tamaño del directorio {dir_1.Nombre} es {dir_1.ObtenerTamanio}");
            Console.WriteLine($"El tamaño del directorio {dir_2.Nombre} es {dir_2.ObtenerTamanio}");
            Console.WriteLine($"El tamaño del directorio {dir_3.Nombre} es {dir_3.ObtenerTamanio}");
            Console.ReadLine();
        }
    }
}

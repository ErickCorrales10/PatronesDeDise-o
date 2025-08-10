using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase JsonAdaptee actúa como un adaptador específico para el formato JSON.
    // Proporciona métodos para cargar y guardar archivos JSON.
    class JsonAdaptee
    {
        // Método que carga un archivo JSON desde la ruta proporcionada.
        // Devuelve una cadena que representa el contenido del archivo JSON.
        public string CargarJson(string rutaArchivo)
        {
            // Mensaje en consola indicando que se está cargando el archivo JSON.
            Console.WriteLine("Cargando JSON desde: " + rutaArchivo);

            // Simulación de carga de datos desde un archivo JSON.
            return "{\"Nombre\": \"Erick\", \"Edad\": 30}"; // Retorna un ejemplo de objeto JSON como cadena.
        }

        // Método que guarda contenido en un archivo JSON en la ruta especificada.
        public void GuardarJson(string rutaArchivo, string contenido)
        {
            // Mensaje en consola indicando que se está guardando el archivo JSON.
            Console.WriteLine("\nGuardando JSON en: " + rutaArchivo);

            // Imprime el contenido que se "guardarían" en el archivo JSON.
            Console.WriteLine(contenido);
        }
    }
}

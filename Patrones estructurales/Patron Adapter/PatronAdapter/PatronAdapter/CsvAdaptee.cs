using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase CsvAdaptee actúa como un adaptador específico para el formato CSV.
    // Proporciona métodos para cargar y guardar archivos CSV.
    class CsvAdaptee
    {
        // Método que carga un archivo CSV desde la ruta proporcionada.
        // Devuelve una lista de arreglos de cadenas, donde cada arreglo representa una fila del archivo.
        public List<string[]> CargarArchivoCsv(string rutaArchivo)
        {
            // Mensaje en consola indicando que se está cargando el archivo CSV.
            Console.WriteLine($"Cargando archivo CSV desde: {rutaArchivo}");

            // Simulación de carga de datos desde un archivo CSV.
            return new List<string[]>
            {
                new string[] { "Nombre", "Edad" }, // Cabecera del CSV
                new string[] { "Erick", "20" },     // Primera fila de datos
                new string[] { "Corrales", "25" }   // Segunda fila de datos
            };
        }

        // Método que guarda los datos en un archivo CSV en la ruta especificada.
        // Recibe una colección de arreglos de cadenas que representan las filas a guardar.
        public void GuardarCsv(string rutaArchivo, IEnumerable<string[]> datos)
        {
            // Mensaje en consola indicando que se está guardando el archivo CSV.
            Console.WriteLine($"Guardando CSV en: {rutaArchivo}");

            // Itera a través de cada fila de datos y la imprime en la consola como si fuera un archivo CSV.
            foreach (var row in datos)
                Console.WriteLine(string.Join(", ", row)); // Une los elementos de la fila con comas y los imprime.
        }
    }
}

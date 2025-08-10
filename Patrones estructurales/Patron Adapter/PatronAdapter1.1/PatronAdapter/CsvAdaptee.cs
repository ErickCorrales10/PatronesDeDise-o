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

            var csvArchivo = new List<string[]>();

            // El bloque using asegura que el StreamReader se cierre automáticamente.
            using (var leer = new StreamReader(rutaArchivo))
            {
                string ?linea;
                while ((linea = leer.ReadLine()) != null) // Mientras haya líneas en el archivo, se lee cada línea.
                {
                    var fila = linea.Split(',');  // Se separa cada línea por comas y se añade a la lista csvArchivo.
                    csvArchivo.Add(fila);
                }
            }  // Al finalizar el bloque using, el archivo se cierra automáticamente.

            return csvArchivo;
        }

        // Método que guarda los datos en un archivo CSV en la ruta especificada.
        // Recibe una colección de arreglos de cadenas que representan las filas a guardar.
        public void GuardarCsv(string rutaArchivo, IEnumerable<string[]> datos)
        {
            // Mensaje en consola indicando que se está guardando el archivo CSV.
            Console.WriteLine($"Guardando CSV en: {rutaArchivo}");

            // El bloque using asegura que el StreamWriter se cierre automáticamente.
            using (var escribir = new StreamWriter(rutaArchivo))
                // Itera a través de cada fila de datos y la guarda en la ruta especifícada como si fuera un archivo CSV.
                foreach (var fila in datos)
                {
                    escribir.WriteLine(string.Join(",", fila)); // Une los elementos de la fila con comas y los guarda en el archivo.
                    Console.WriteLine(string.Join(", ", fila)); // Imprime el contenido que se guarda en el archivo CSV.
                }
        }
    }
}

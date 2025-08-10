using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase XmlAdaptee actúa como un adaptador específico para el formato XML.
    // Proporciona métodos para cargar y guardar archivos XML.
    class XmlAdaptee
    {
        // Método que carga un archivo XML desde la ruta proporcionada.
        // Devuelve una cadena que representa el contenido del archivo XML.
        public string CargarXml(string rutaArchivo)
        {
            // Mensaje en consola indicando que se está cargando el archivo XML.
            Console.WriteLine("Cargando XML desde: " + rutaArchivo);

            // Carga de datos desde un archivo XML.
            return File.ReadAllText(rutaArchivo); // Retorna un ejemplo de objeto XML como cadena.
        }

        // Método que guarda contenido en un archivo XML en la ruta especificada.
        public void GuardarXml(string rutaArchivo, string contenido)
        {
            // Mensaje en consola indicando que se está guardando el archivo XML.
            Console.WriteLine("Guardando XML en: " + rutaArchivo);

            // Imprime el contenido que se guardará en el archivo XML.
            Console.WriteLine(contenido);
            File.WriteAllText(rutaArchivo, contenido); // Escribe en el archivo especifícado el contenido dado
        }
    }
}

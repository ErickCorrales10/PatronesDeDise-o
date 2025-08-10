using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La interfaz ILectorAchivos define la estructura que deben seguir las clases 
    // que implementan la funcionalidad de lectura y escritura de archivos.
    interface ILectorAchivos
    {
        // Método que se encarga de leer un archivo desde una ruta especificada.
        // Devuelve el contenido del archivo como una cadena de texto.
        string LeerArchivo(string rutaArchivo);

        // Método que se encarga de escribir contenido en un archivo en la ruta especificada.
        // Acepta la ruta del archivo y el contenido a escribir.
        void EscribirArchivo(string rutaArchivo, string contenido);
    }
}

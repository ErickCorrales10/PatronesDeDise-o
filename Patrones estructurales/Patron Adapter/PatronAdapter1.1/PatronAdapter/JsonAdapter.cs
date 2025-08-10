using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase JsonAdapter implementa la interfaz ILectorAchivos y actúa como un adaptador 
    // que permite que el cliente interactúe con JsonAdaptee de manera uniforme.
    class JsonAdapter : ILectorAchivos
    {
        // Campo privado que almacena una instancia de JsonAdaptee.
        private JsonAdaptee _jsonAdaptee;

        // Constructor que inicializa el adaptador creando una nueva instancia de JsonAdaptee.
        public JsonAdapter()
        {
            _jsonAdaptee = new JsonAdaptee();
        }

        // Método que lee un archivo JSON desde la ruta especificada.
        public string LeerArchivo(string rutaArchivo)
        {
            // Llama al método CargarJson de JsonAdaptee para obtener los datos del archivo JSON.
            return _jsonAdaptee.CargarJson(rutaArchivo);
        }

        // Método que escribe contenido en un archivo JSON en la ruta especificada.
        public void EscribirArchivo(string rutaArchivo, string contenido)
        {
            // Llama al método GuardarJson de JsonAdaptee para guardar los datos en el archivo JSON.
            _jsonAdaptee.GuardarJson(rutaArchivo, contenido);
        }
    }
}

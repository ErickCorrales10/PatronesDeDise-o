using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase CsvAdapter implementa la interfaz ILectorAchivos y actúa como un adaptador 
    // que permite que el cliente interactúe con CsvAdaptee de manera uniforme.
    class CsvAdapter : ILectorAchivos
    {
        // Campo privado que almacena una instancia de CsvAdaptee.
        private CsvAdaptee _csvAdaptee;

        // Constructor que inicializa el adaptador creando una nueva instancia de CsvAdaptee.
        public CsvAdapter()
        {
            _csvAdaptee = new CsvAdaptee();
        }

        // Método que lee un archivo CSV desde la ruta especificada.
        public string LeerArchivo(string rutaArchivo)
        {
            // Llama al método CargarArchivoCsv de CsvAdaptee para obtener los datos del archivo CSV.
            var csvDatos = _csvAdaptee.CargarArchivoCsv(rutaArchivo);

            // Une las filas y columnas de datos en un formato de texto legible.
            return string.Join("\n", csvDatos.Select(filas => string.Join(", ", filas)));
        }

        // Método que escribe contenido en un archivo CSV en la ruta especificada.
        public void EscribirArchivo(string rutaArchivo, string contenido)
        {
            // Divide el contenido en filas y luego en columnas para convertirlo en el formato requerido por CsvAdaptee.
            var filas = contenido.Split('\n').Select(filas => filas.Split(',').ToArray()).ToList();

            // Llama al método GuardarCsv de CsvAdaptee para guardar los datos en el archivo CSV.
            _csvAdaptee.GuardarCsv(rutaArchivo, filas);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase Cliente representa el usuario del sistema, que interactúa con archivos
    // a través de una interfaz general ILectorAchivos, sin preocuparse del formato específico.
    class Cliente
    {
        // Campo privado que contiene una referencia a una implementación concreta de ILectorAchivos.
        // Esto permite que el cliente use cualquier clase que implemente la interfaz ILectorAchivos.
        private ILectorAchivos _archivo;

        // Constructor que recibe una implementación de ILectorAchivos e inicializa el campo _archivo.
        public Cliente(ILectorAchivos archivo)
        {
            _archivo = archivo;
        }

        // Método para mostrar el contenido de un archivo. 
        // Llama al método LeerArchivo de ILectorAchivos usando la ruta del archivo proporcionada.
        public void MostrarArchivo(string rutaArchivo)
        {
            // Se obtiene el contenido del archivo a través del método LeerArchivo de ILectorAchivos.
            string contenido = _archivo.LeerArchivo(rutaArchivo);

            // Se imprime el contenido del archivo en la consola.
            Console.WriteLine("\nContenido del archivo:\n" + contenido + "\n");
        }

        // Método para guardar el contenido en un archivo.
        // Llama al método EscribirArchivo de ILectorAchivos usando la ruta del archivo y el contenido.
        public void GuardarArchivo(string rutaArchivo, string contenido)
        {
            // El método EscribirArchivo de ILectorAchivos guarda el contenido en la ruta especificada.
            _archivo.EscribirArchivo(rutaArchivo, contenido);
        }
    }
}

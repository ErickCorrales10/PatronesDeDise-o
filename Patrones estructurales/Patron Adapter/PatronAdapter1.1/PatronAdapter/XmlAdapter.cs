using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronAdapter
{
    // La clase XmlAdapter implementa la interfaz ILectorAchivos.
    // Actúa como un adaptador para la clase XmlAdaptee, permitiendo
    // que se manejen archivos XML a través de una interfaz común.
    class XmlAdapter : ILectorAchivos
    {
        // Instancia de la clase XmlAdaptee que proporciona la funcionalidad específica para XML.
        private XmlAdaptee _xmlAdaptee;

        // Constructor que inicializa el adaptee.
        public XmlAdapter()
        {
            _xmlAdaptee = new XmlAdaptee(); // Crea una nueva instancia de XmlAdaptee.
        }

        // Método que lee un archivo XML utilizando el adaptee.
        public string LeerArchivo(string rutaArchivo)
        {
            // Llama al método CargarXml del XmlAdaptee para obtener el contenido del archivo XML.
            return _xmlAdaptee.CargarXml(rutaArchivo);
        }

        // Método que escribe contenido en un archivo XML utilizando el adaptee.
        public void EscribirArchivo(string rutaArchivo, string contenido)
        {
            // Llama al método GuardarXml del XmlAdaptee para guardar el contenido en el archivo XML.
            _xmlAdaptee.GuardarXml(rutaArchivo, contenido);
        }
    }
}

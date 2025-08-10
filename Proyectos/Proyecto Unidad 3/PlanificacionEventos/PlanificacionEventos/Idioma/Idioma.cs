using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Resources;
using MetroFramework.Forms;
using System.Windows.Forms;

namespace PlanificacionEventos
{
    // Clase estática para manejar la configuración del idioma en la aplicación
    static class Idioma
    {
        // Administrador de recursos para cargar las cadenas de texto en diferentes idiomas
        private static ResourceManager _resourceManager = new ResourceManager("PlanificacionEventos.Idioma.Strings", typeof(Idioma).Assembly);

        // Propiedad para mantener la cultura o idioma predeterminado (español)
        public static CultureInfo Cultura { get; private set; } =  new CultureInfo("es");

        // Método para modificar el idioma/cultura de la aplicación
        public static void ModificarIdioma(string idioma)
        {
            // Verifica si el idioma es español
            if (idioma == "es")
                Cultura = new CultureInfo("es-ES");

            // Verifica si el idioma es inglés
            else if (idioma == "en")
                Cultura = new CultureInfo("en_US");

            // Llama al método para actualizar los recursos con el nuevo idioma
            ActualizarRecursos();

        }

        // Método privado para actualizar los recursos de las ventanas abiertas
        private static void ActualizarRecursos()
        {
            // Recorre todas las formas abiertas en la aplicación que son de tipo MetroForm
            foreach (MetroForm form in Application.OpenForms.OfType<MetroForm>())
                // Verifica si la forma es la ventana principal del menú
                if (form is FormVentanaMenu principal)
                {
                    if (principal.Visible) 
                        principal.CargarIdioma();
                    else
                        principal.CargarIdioma();
                }

                // Verifica si la forma es la ventana de configuración
                else if (form is FormConfiguracion configuracion)
                    configuracion.CargarIdioma();
        }

        // Método para obtener un recurso de texto basado en la clave y el idioma actual
        public static string ObtenerRecurso(string clave) => _resourceManager.GetString(clave, Cultura);
    }
}

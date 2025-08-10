using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlanificacionEventos
{
    // Clase estática Tema que gestiona la configuración del tema visual de la aplicación
    static class Tema
    {
        // Propiedad que almacena el tema actual de la aplicación, con un valor predeterminado de "oscuro"
        public static MetroFramework.MetroThemeStyle TemaActual { get; private set; } = MetroFramework.MetroThemeStyle.Dark;

        // Método que permite cambiar el tema de la aplicación
        // Cambia el tema dependiendo del parámetro recibido ("oscuro" o cualquier otro valor)
        public static void CambiarTema(string tema)
        {
            // Si el parámetro es "oscuro", se establece el tema oscuro
            if (tema == "oscuro")
                TemaActual = MetroFramework.MetroThemeStyle.Dark;
            // Si el parámetro es diferente, se establece el tema claro
            else
                TemaActual = MetroFramework.MetroThemeStyle.Light;

            // Llama al método para aplicar el tema a todas las ventanas abiertas
            AplicarTema();
        }

        // Método que aplica el tema seleccionado a todas las ventanas abiertas
        public static void AplicarTema()
        {
            // Recorre todas las ventanas abiertas en la aplicación
            foreach (MetroForm form in Application.OpenForms.OfType<MetroForm>())
            {
                // Si la ventana es una instancia de FormVentanaMenu, aplica el tema
                if (form is FormVentanaMenu principal)
                {
                    // Si la ventana es visible, recarga el tema
                    if (principal.Visible)
                        principal.CargarTema();
                    // Si no está visible, también recarga el tema
                    else
                        principal.CargarTema();
                }
                // Si la ventana es una instancia de FormConfiguracion, también aplica el tema
                else if (form is FormConfiguracion configuracion)
                    configuracion.CargarTema();
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlanificacionEventos
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormVentanaMenu("español", "oscuro"));
            // Application.Run(new FormConfiguracion("español", "oscuro"));
            // Application.Run(new FormCrearEvento("español", "oscuro"));
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework;
using MetroFramework.Forms;

namespace PlanificacionEventos
{
    // Formulario para configurar idioma, tema y volumen de música de fondo en la aplicación
    public partial class FormConfiguracion : MetroForm
    {
        // Constructor que recibe el idioma y tema como parámetros y configura el formulario
        public FormConfiguracion(string idioma, string tema)
        {
            InitializeComponent();

            // Configura el idioma del formulario según el valor recibido
            if (idioma == "español")
            {
                metroToggleEspañol.Checked = true;
                metroToggleIngles.Checked = false;
            }

            else
            {
                metroToggleEspañol.Checked = false;
                metroToggleIngles.Checked = true;
            }

            // Configura el tema del formulario según el valor recibido
            if (tema == "oscuro")
            {
                metroToggleTemaOscuro.Checked = true;
                metroToggleTemaClaro.Checked = false;
            }

            else
            {
                metroToggleTemaOscuro.Checked = false;
                metroToggleTemaClaro.Checked = true;
            }

            // Carga las configuraciones de idioma y tema en el formulario
            CargarIdioma();
            CargarTema();

        }

        // Botón "Regresar" que abre el formulario principal con las configuraciones seleccionadas
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FormVentanaMenu ventanaMenu;

            // Verifica el idioma y tema seleccionados y abre el formulario principal con estos valores
            if (metroToggleEspañol.Checked && metroToggleTemaOscuro.Checked)
            {
                ventanaMenu = new FormVentanaMenu("español", "oscuro");
                ventanaMenu.Show();
            }

            else if (metroToggleEspañol.Checked && metroToggleTemaClaro.Checked)
            {
                ventanaMenu = new FormVentanaMenu("español", "claro");
                ventanaMenu.Show();
            }

            else if (metroToggleIngles.Checked && metroToggleTemaOscuro.Checked)
            {
                ventanaMenu = new FormVentanaMenu("ingles", "oscuro");
                ventanaMenu.Show();
            }

            else
            {
                ventanaMenu = new FormVentanaMenu("ingles", "claro");
                ventanaMenu.Show();
            }

            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Control deslizante para ajustar el volumen de la música de fondo
        private void metroTrackBar1_Scroll(object sender, ScrollEventArgs e)
        {
            MusicaFondo.ModificarVolumen(metroTrackBar1.Value);
        }

        private void FormConfiguracion_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // Cambia el idioma al inglés o español cuando se selecciona el toggle correspondiente
        private void metroToggleIngles_CheckedChanged(object sender, EventArgs e)
        {
            if (metroToggleIngles.Checked)
            {
                Idioma.ModificarIdioma("en"); // Cambiar a inglés
                metroToggleEspañol.Checked = false;
            }

            else
            {
                Idioma.ModificarIdioma("es"); // Cambiar español
                metroToggleEspañol.Checked = true;
            }
        }

        private void metroToggleEspañol_CheckedChanged(object sender, EventArgs e)
        {
            if (metroToggleEspañol.Checked)
            {
                Idioma.ModificarIdioma("es"); // Cambiar a español
                metroToggleIngles.Checked = false;
            }

            else
            {
                Idioma.ModificarIdioma("en"); // Cambiar a inglés
                metroToggleIngles.Checked = true;
            }
        }

        // Método para cargar y aplicar el idioma seleccionado en los textos del formulario
        public void CargarIdioma()
        {
            // Modificar el idioma del form
            gbSonido.Text = Idioma.ObtenerRecurso("Sonido");
            gbIdioma.Text = Idioma.ObtenerRecurso("Idioma");
            btnSalir.Text = Idioma.ObtenerRecurso("Salir");
            btnRegresar.Text = Idioma.ObtenerRecurso("Regresar");
            lblEspañol.Text = Idioma.ObtenerRecurso("Español");
            lblIngles.Text = Idioma.ObtenerRecurso("Ingles");
            lblTemaClaro.Text = Idioma.ObtenerRecurso("TemaClaro");
            lblTemaOscuro.Text = Idioma.ObtenerRecurso("TemaOscuro");
            gbTema.Text = Idioma.ObtenerRecurso("Tema");
            

            this.Text = Idioma.ObtenerRecurso("TituloConfiguracion");
            this.Refresh();
        }

        // Cambia el tema al oscuro cuando se selecciona el toggle correspondiente
        private void metroToggleTemaOscuro_CheckedChanged(object sender, EventArgs e)
        {
            if (metroToggleTemaOscuro.Checked)
            {
                Tema.CambiarTema("oscuro"); // Cambiar a oscuro
                metroToggleTemaClaro.Checked = false;
            }
            else
            {
                Tema.CambiarTema("claro"); // Cambiar a claro
                metroToggleTemaClaro.Checked = true;
            }
        }

        private void metroToggleTemaClaro_CheckedChanged(object sender, EventArgs e)
        {
            if (metroToggleTemaClaro.Checked)
            {
                Tema.CambiarTema("claro"); // Cambiar a claro
                metroToggleTemaOscuro.Checked = false;
            }
            else
            {
                Tema.CambiarTema("oscuro"); // Cambiar a oscuro
                metroToggleTemaOscuro.Checked = true;
            }
        }

        // Método para cargar y aplicar el tema seleccionado en el estilo del formulario
        public void CargarTema()
        {
            this.Theme = Tema.TemaActual;

            if (this.Theme == MetroFramework.MetroThemeStyle.Light)
            {
                this.Style = MetroFramework.MetroColorStyle.Black;
                gbSonido.ForeColor = Color.Black;
                metroTrackBar1.Theme = MetroThemeStyle.Light;
                gbIdioma.ForeColor = Color.Black;
                lblEspañol.ForeColor = Color.Black;
                lblIngles.ForeColor = Color.Black;
                lblTemaClaro.ForeColor = Color.Black;
                lblTemaOscuro.ForeColor = Color.Black;
                gbTema.ForeColor = Color.Black;
                metroToggleEspañol.Theme = MetroThemeStyle.Light;
                metroToggleIngles.Theme = MetroThemeStyle.Light;
                metroToggleTemaClaro.Theme = MetroThemeStyle.Light;
                metroToggleTemaOscuro.Theme = MetroThemeStyle.Light;
            }

            else
            {
                this.Style = MetroFramework.MetroColorStyle.Blue;
                gbSonido.ForeColor = Color.White;
                metroTrackBar1.Theme = MetroThemeStyle.Dark;
                gbIdioma.ForeColor = Color.White;
                lblEspañol.ForeColor = Color.White;
                lblIngles.ForeColor = Color.White;
                lblTemaClaro.ForeColor = Color.White;
                lblTemaOscuro.ForeColor = Color.White;
                gbTema.ForeColor = Color.White;
                metroToggleEspañol.Theme = MetroThemeStyle.Dark;
                metroToggleIngles.Theme = MetroThemeStyle.Dark;
                metroToggleTemaClaro.Theme = MetroThemeStyle.Dark;
                metroToggleTemaOscuro.Theme = MetroThemeStyle.Dark;
            }

            this.Refresh();
        }
    }
}

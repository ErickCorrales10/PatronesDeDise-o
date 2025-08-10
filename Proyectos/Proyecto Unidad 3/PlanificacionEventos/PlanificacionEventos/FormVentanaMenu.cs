using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Forms;
using System.Globalization;
using System.Resources;
using System.Security.Policy;
using System.Diagnostics;

namespace PlanificacionEventos
{
    // Clase que representa la ventana principal del menú en la aplicación de planificación de eventos
    public partial class FormVentanaMenu : MetroForm
    {
        // Variables privadas que almacenan el idioma y el tema seleccionados
        private string _idioma;
        private string _tema;

        // Listas de eventos e información de eventos
        private List<Evento> eventos = new List<Evento>();
        private List<InformacionEvento> _infoEvento = new List<InformacionEvento>();

        // Constructor que recibe el idioma y el tema para configurar la ventana
        public FormVentanaMenu(string idioma, string tema)
        {
            InitializeComponent();
            MusicaFondo.Play();
            _idioma = idioma;
            CargarIdioma();
            _tema = tema;
            CargarTema();
        }

        // Constructor sobrecargado que recibe los eventos y la información del evento además del idioma y tema
        public FormVentanaMenu(string idioma, string tema, List<Evento> eventos, List<InformacionEvento> infoEvento)
        {
            InitializeComponent();
            MusicaFondo.Play();
            _idioma = idioma;
            CargarTema();
            _tema = tema;
            CargarTema();
            this.eventos = eventos;
            _infoEvento = infoEvento;
            foreach (var evento in eventos)
            {
                Console.WriteLine("Los eventos registrados son: " + evento.Descripcion);
                evento.MostrarDetalles();
                Console.WriteLine($"Costo total del Evento: $" + evento.Costo);
            }
        }

        // Evento de cierre del formulario, detiene la aplicación al cerrarse la ventana
        private void FormVentanaMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // Evento de clic en el botón de eliminar evento, pero no se ha implementado la lógica
        private void btnEliminarEvento_Click(object sender, EventArgs e)
        {

        }

        // Evento de clic en el botón de salir, cierra la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Evento de clic en el botón de configuración, abre la ventana de configuración
        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            FormConfiguracion configuracion = new FormConfiguracion(_idioma, _tema);
            configuracion.Show();
            this.Hide();
        }

        // Método para aplicar el cambio de idioma
        public void CargarIdioma()
        {
            // Cambia los textos de los controles usando las claves en el archivo de recursos
            btnCrearEvento.Text = Idioma.ObtenerRecurso("CrearEvento");
            btnCancelarEvento.Text = Idioma.ObtenerRecurso("CancelarEvento");
            btnMostrarEventosPendientes.Text = Idioma.ObtenerRecurso("EventosProgramados");
            btnHistorialEventos.Text = Idioma.ObtenerRecurso("HistorialDeEventos");
            btnAdministrarEventos.Text = Idioma.ObtenerRecurso("AdministrarEvento");
            btnGenerarReciboEvento.Text = Idioma.ObtenerRecurso("GenerarRecibo");
            btnVerServicios.Text = Idioma.ObtenerRecurso("ServiciosEvento");
            btnPresupuestosCostos.Text = Idioma.ObtenerRecurso("PresupuestoEvento");
            
            btnConfiguracion.Text = Idioma.ObtenerRecurso("TituloConfiguracion");
            btnSalir.Text = Idioma.ObtenerRecurso("Salir");

            this.Text = Idioma.ObtenerRecurso("TituloMenuPrincipal");
            this.Refresh();
            
        }

        // Método para aplicar el cambio de tema
        public void CargarTema()
        {
            this.Theme = Tema.TemaActual;

            if (this.Theme == MetroFramework.MetroThemeStyle.Light)
            {
                this.Style = MetroFramework.MetroColorStyle.Black;
                lblSeparador8.BackColor = Color.Black;
                metroPanelMenu.Theme = MetroFramework.MetroThemeStyle.Light;
            }

            else
            {
                this.Style = MetroFramework.MetroColorStyle.Blue;
                lblSeparador8.BackColor = Color.Cyan;
                metroPanelMenu.Theme = MetroFramework.MetroThemeStyle.Dark;
            }

            this.Refresh();
        }

        // Evento de clic en el botón de crear evento, abre la ventana para crear un nuevo evento
        private void btnCrearEvento_Click(object sender, EventArgs e)
        {
            FormCrearEvento crearEvento = new FormCrearEvento(_idioma, _tema, eventos, _infoEvento);
            crearEvento.Show();
            this.Hide();
        }

        // Evento de clic en el botón de mostrar eventos pendientes, abre la ventana con los eventos programados
        private void btnMostrarEventosPendientes_Click(object sender, EventArgs e)
        {
            if (eventos == null || eventos.Count == 0)
                MessageBox.Show("No hay eventos para mostrar", "No eventos en el sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

            else
            {
                FormEventosPendientes eventosProgramados = new FormEventosPendientes(eventos, _tema, _idioma, _infoEvento);
                eventosProgramados.Show();
            }
        }
    }
}

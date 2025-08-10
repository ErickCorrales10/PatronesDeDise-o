using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CreacionPersonajesVideojuego.FormsCreacionPersonajes;

namespace CreacionPersonajesVideojuego
{
    // Clase principal del formulario de la aplicación
    public partial class MainForm : Form
    {
        // Constructor de la clase MainForm
        public MainForm()
        {
            InitializeComponent();
        }

        // Evento que se ejecuta cuando se hace clic en el botón "Crear Personaje"
        private void btnCrearPersonaje_Click(object sender, EventArgs e)
        {
            // Crea una nueva instancia del formulario "SeleccionarPersonaje" que permitirá al usuario seleccionar los detalles del personaje
            SeleccionarPersonaje seleccionar =new SeleccionarPersonaje();
            
            // Muestra el formulario "SeleccionarPersonaje"
            seleccionar.Show();
;
            // Oculta el formulario principal actual ("MainForm") para que el usuario vea solo el formulario de selección
            this.Hide();
        }

        // Evento que se ejecuta cuando se hace clic en el botón "Salir"
        private void btnSalir_Click(object sender, EventArgs e)
        {
            var confirmarSalida = MessageBox.Show("¿Desea Salir?", "Confirmar salida", MessageBoxButtons.YesNo);

            // Si el usuario confirma que quiere salir (presiona "Yes"), se cierra la aplicación
            if (confirmarSalida == DialogResult.Yes)
                Application.Exit();

        }

        // Evento que se ejecuta cuando se hace clic en el botón "Ver Personajes Creados"
        private void btnVerPersonajesCreados_Click(object sender, EventArgs e)
        {
            // Crea una nueva instancia del formulario "MostrarDatosForm" que muestra los personajes creados
            MostrarDatosForm mostrarDatos = new MostrarDatosForm();

            // Muestra el formulario "MostrarDatosForm"
            mostrarDatos.Show();

            // Oculta el formulario principal ("MainForm")
            this.Hide();
        }

        // Evento que se ejecuta cuando el formulario principal se está cerrando
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

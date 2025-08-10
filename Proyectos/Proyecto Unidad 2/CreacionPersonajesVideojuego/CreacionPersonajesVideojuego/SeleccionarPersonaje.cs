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
    // Clase SeleccionarPersonaje que hereda de Form (Windows Forms)
    public partial class SeleccionarPersonaje : Form
    {
        // Constructor de la clase SeleccionarPersonaje
        public SeleccionarPersonaje()
        {
            InitializeComponent();
        }

        // Evento que se dispara cuando se hace clic en el botón para seleccionar un personaje
        private void button1_Click(object sender, EventArgs e)
        {
            // Si el botón de radio "Futurista" está seleccionado
            if (rbtnFuturista.Checked)
            {
                // Crea un nuevo formulario para crear un personaje futurista
                CrearPersonajeForm personaje_futurista = new CrearPersonajeForm("Futurista");
                
                // Muestra el formulario de creación de personaje futurista
                personaje_futurista.Show();
                this.Hide();
            }

            // Si el botón de radio "Medieval" está seleccionado
            else if (rbtnMedieval.Checked)
            {

                // Crea un nuevo formulario para crear un personaje medieval
                CrearPersonajeForm personaje_medieval = new CrearPersonajeForm("Medieval");

                // Muestra el formulario de creación de personaje medieval
                personaje_medieval.Show();
                this.Hide();
            }

            // Si el botón de radio "Moderno" está seleccionado
            else if (rbtnModerno.Checked)
            {
                // Crea un nuevo formulario para crear un personaje moderno
                CrearPersonajeForm personaje_moderno = new CrearPersonajeForm("Moderno");

                // Muestra el formulario de creación de personaje moderno
                personaje_moderno.Show();

                // Oculta el formulario actual
                this.Hide();
            }

            // Si ningún botón de radio está seleccionado
            else
                MessageBox.Show("Por favor seleccione una opción");
        }

        // Evento que se ejecuta cuando se intenta cerrar el formulario
        private void SeleccionarPersonaje_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

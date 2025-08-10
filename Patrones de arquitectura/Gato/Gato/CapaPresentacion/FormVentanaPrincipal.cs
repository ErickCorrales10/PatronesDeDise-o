using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gato
{
    public partial class FormVentanaPrincipal : Form
    {
        // Constructor del Form
        public FormVentanaPrincipal()
        {
            InitializeComponent();
        }

        // Método para salir de la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Método para manejar el evento al dar click en cerrar la ventana
        private void FormVentanaPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        // Método para manejar el evento al hacer click en el botón para jugar uno contra uno
        private void btn1vs1_Click(object sender, EventArgs e)
        {
            FormJugar jugar = new FormJugar();
            jugar.Show();
            this.Hide();
        }

        // Método para manejar el evento al hacar click en el botón para jugar contra la Cpu
        private void btn1vsCpu_Click(object sender, EventArgs e)
        {
            FormJugadorVsCpu jugadorVsCpu = new FormJugadorVsCpu();
            jugadorVsCpu.Show();
            this.Hide();
        }
    }
}

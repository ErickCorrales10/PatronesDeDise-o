using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace NivelesVideojuego
{
    public partial class FormConfiguraciones : Form
    {
        public FormConfiguraciones()
        {
            InitializeComponent();
        }

        private void FormConfiguraciones_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void FormConfiguraciones_FormClosed(object sender, FormClosedEventArgs e)
        {
           
        }

        private void tbSonido_Scroll(object sender, EventArgs e)
        {
            // El valor del volumen en Windows Media Player va de 0 a 100
            Audio.ModificarVolumen(tbSonido.Value);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FormNiveles principal = new FormNiveles();
            principal.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace NivelesVideojuego
{
    public partial class FormNiveles : Form
    {
        private WindowsMediaPlayer player = new WindowsMediaPlayer();

        public FormNiveles()
        {
            InitializeComponent();
            Audio.Play();
        }

        private void flowPanelMenu_SizeChanged(object sender, EventArgs e)
        {
            btnCrearNuevoNivel.Width = flowPanelMenu.ClientSize.Width - 2;
        }

        private void btnCrearNuevoNivel_Click(object sender, EventArgs e)
        {
            FormCrearNivel crearNivel = new FormCrearNivel();
            crearNivel.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnConfiguraciones_Click(object sender, EventArgs e)
        {
            FormConfiguraciones configuraciones = new FormConfiguraciones();
            configuraciones.Show();
            this.Hide();

        }
    }
}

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
    public partial class FormJugar : Form
    {
        // Creación de evento para el click de los botones
        public event EventHandler BotonClick;

        // Creación del objeto para controlar el juego vs la Cpu
        private ControlesJuego _controlador;

        // Constructor del Form
        public FormJugar()
        {
            InitializeComponent();

            _controlador = new ControlesJuego(this);

            // Asignamos el evento BotonClick al evento del click en los botones
            btn01.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn02.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn03.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn04.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn05.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn06.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn07.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn08.Click += (sender, e) => BotonClick?.Invoke(sender, e);
            btn09.Click += (sender, e) => BotonClick?.Invoke(sender, e);

        }

        // Método para salir del form
        private void FormJugar_FormClosing(object sender, FormClosingEventArgs e) =>
            Application.Exit();

        // Método para obtener las coordenadas del botón seleccionado por el jugador actual
        public (int, int) ObtenerCoordenadaBoton(string nombreBoton)
        {
            // Campos que representan la posición del botón en el tablero
            int fila = -1;
            int columna = -1;

            // Switch para asignar la posición del botón seleccionado
            switch (nombreBoton)
            {
                case "btn01":
                    fila = 0;
                    columna = 0;
                    break;
                case "btn02":
                    fila = 1;
                    columna = 0;
                    break;
                case "btn03":
                    fila = 2;
                    columna = 0;
                    break;
                case "btn04":
                    fila = 0;
                    columna = 1;
                    break;
                case "btn05":
                    fila = 1;
                    columna = 1;
                    break;
                case "btn06":
                    fila = 2;
                    columna = 1;
                    break;
                case "btn07":
                    fila = 0;
                    columna = 2;
                    break;
                case "btn08":
                    fila = 1;
                    columna = 2;
                    break;
                case "btn09":
                    fila = 2;
                    columna = 2;
                    break;
                default:
                    fila = -1;
                    columna = -1;
                    break;
            }

            // Retornar los valores como tupla
            return (fila, columna);

        }

        public void ActualizarTurno(string turno) =>
            lblTurno.Text = $"Turno: {turno}";

        // Método para reinicar el tablero
        public void ReiniciarTablero()
        {
            btn01.Enabled = true;
            btn02.Enabled = true;
            btn03.Enabled = true;
            btn04.Enabled = true;
            btn05.Enabled = true;
            btn06.Enabled = true;
            btn07.Enabled = true;
            btn08.Enabled = true;
            btn09.Enabled = true;

            btn01.BackgroundImage = null;
            btn02.BackgroundImage = null;
            btn03.BackgroundImage = null;
            btn04.BackgroundImage = null;
            btn05.BackgroundImage = null;
            btn06.BackgroundImage = null;
            btn07.BackgroundImage = null;
            btn08.BackgroundImage = null;
            btn09.BackgroundImage = null;
        }

        // Método para volver al menú principal
        public void VolverAlMenuPrincipal()
        {
            FormVentanaPrincipal menu = new FormVentanaPrincipal();
            menu.Show();
            this.Hide();
        }
    }
}

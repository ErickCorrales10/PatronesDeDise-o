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
    public partial class FormJugadorVsCpu : Form
    {
        // Creación de evento para el click de los botones
        public event EventHandler BotonClick;

        // Creación del objeto para controlar el juego vs la Cpu
        private ControlesJuegoVsCpu controlador;

        // Constructor del Form
        public FormJugadorVsCpu()
        {
            InitializeComponent();

            controlador = new ControlesJuegoVsCpu(this);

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
        private void FormJugadorVsCpu_FormClosing(object sender, FormClosingEventArgs e) =>
            Application.Exit();

        // Método para obtener las coordenadas del botón seleccionado por el jugador
        public (int, int) ObtenerCoordenadasBoton(string nombreBoton)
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

        // Método para obtener la posición del botón seleccionado por la Cpu
        public void ObtenerCoordenadasBotonCpu(int fila, int columna)
        {
            // Condicional para definir la posición del botón seleccionado por la Cpu
            if (fila == 0 && columna == 0)
            {
                btn01.BackgroundImage = Properties.Resources.O__1_;
                btn01.BackgroundImageLayout = ImageLayout.Stretch;
                btn01.Enabled = false;
            }

            else if (fila == 1 && columna == 0)
            {
                btn02.BackgroundImage = Properties.Resources.O__1_;
                btn02.BackgroundImageLayout = ImageLayout.Stretch;
                btn02.Enabled = false;
            }

            else if (fila == 2 && columna == 0)
            {
                btn03.BackgroundImage = Properties.Resources.O__1_;
                btn03.BackgroundImageLayout = ImageLayout.Stretch;
                btn03.Enabled = false;
            }

            else if (fila == 0 && columna == 1)
            {
                btn04.BackgroundImage = Properties.Resources.O__1_;
                btn04.BackgroundImageLayout = ImageLayout.Stretch;
                btn04.Enabled = false;
            }

            else if (fila == 1 && columna == 1)
            {
                btn05.BackgroundImage = Properties.Resources.O__1_;
                btn05.BackgroundImageLayout = ImageLayout.Stretch;
                btn05.Enabled = false;
            }

            else if (fila == 2 && columna == 1)
            {
                btn06.BackgroundImage = Properties.Resources.O__1_;
                btn06.BackgroundImageLayout = ImageLayout.Stretch;
                btn06.Enabled = false;
            }

            else if (fila == 0 && columna == 2)
            {
                btn07.BackgroundImage = Properties.Resources.O__1_;
                btn07.BackgroundImageLayout = ImageLayout.Stretch;
                btn07.Enabled = false;
            }

            else if (fila == 1 && columna == 2)
            {
                btn08.BackgroundImage = Properties.Resources.O__1_;
                btn08.BackgroundImageLayout = ImageLayout.Stretch;
                btn08.Enabled = false;
            }

            else
            {
                btn09.BackgroundImage = Properties.Resources.O__1_;
                btn09.BackgroundImageLayout = ImageLayout.Stretch;
                btn09.Enabled = false;
            }
        }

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

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PiscinaDeObjetos
{
    // La clase Enemigo es parte de la implementación del patrón Piscina de Objetos.
    // En lugar de crear y destruir objetos repetidamente, los objetos (enemigos) se reutilizan.
    public class Enemigo
    {
        // El PictureBox representa la entidad gráfica del enemigo en el juego.
        public PictureBox Picture { get; private set; }

        // Un Timer que controla el movimiento del enemigo.
        private Timer _movimientoTimer;

        private PoolDeEnemigos _pool; // Referencia a la piscina de enemigos

        // Constructor de la clase Enemigo
        public Enemigo(PoolDeEnemigos pool)
        {
            _pool = pool;

            // Se crea el PictureBox para representar al enemigo visualmente en la interfaz
            // Estos objetos se reutilizan gracias al patrón de piscina de objetos.
            Picture = new PictureBox
            {
                Size = new Size(50, 50), // Tamaño del enemigo
                Image = Properties.Resources.nave2,
                SizeMode = PictureBoxSizeMode.StretchImage, // Ajuste de la imagen al tamaño del PictureBox
                BackColor = Color.Transparent,
                Visible = true, // El enemigo será visible cuando se inicie
            };

            // El temporizador se encarga de mover al enemigo automáticamente.
            _movimientoTimer = new Timer();
            _movimientoTimer.Interval = 50; // Intervalo en milisegundos para controlar la velocidad de movimiento
            _movimientoTimer.Tick += Mover; // Cada tick del temporizador moverá al enemigo

        }

        // Método que inicia al enemigo en una posición específica dentro del juego.
        // Este método se utiliza cuando el enemigo es tomado de la piscina de objetos para ser reutilizado.
        public void Iniciar(Point posicionInicial)
        {
            // Se establece la posición inicial del enemigo y se asegura de que sea visible.
            Picture.Location = posicionInicial;
            Picture.Visible = true;

            // Se inicia el temporizador que mueve al enemigo, activando su comportamiento.
            _movimientoTimer.Start();

            // Agrega el enemigo al panel de juego en el formulario principal (Form1).
            // Aquí no se crea un nuevo enemigo, se reutiliza uno que ya estaba en la piscina.
            (Application.OpenForms["Form1"] as Form1)?.PanelJuego.Controls.Add(Picture);
        }

        // Método que detiene el movimiento del enemigo y lo retira de la pantalla.
        // Cuando se detiene, el enemigo vuelve a la piscina para ser reutilizado más tarde.
        public void Detener()
        {
            // Se detiene el temporizador para que el enemigo deje de moverse.
            _movimientoTimer.Stop();

            // El enemigo es movido fuera del área visible (por ejemplo, a la posición 1000, 1000).
            // Esto es solo temporal, ya que el enemigo será reutilizado por la piscina.
            Picture.Location = new Point(1000, 1000);

            // El PictureBox del enemigo se retira del panel de juego, pero el objeto enemigo sigue existiendo en la piscina.
            (Application.OpenForms["Form1"] as Form1)?.PanelJuego.Controls.Remove(Picture); // Eliminar de panel
        }

        // Método que se ejecuta cada vez que el temporizador hace un "tick".
        // Controla el movimiento del enemigo en la pantalla.
        private void Mover(object sender, EventArgs e)
        {
            // Mueve el enemigo hacia abajo en la pantalla (5 píxeles cada tick).
            Picture.Top += 5;

            // Si el enemigo sale de la pantalla (es decir, más allá de los 660 píxeles en Y),
            // se detiene y se vuelve a agregar a la piscina de objetos.
            if (Picture.Top > 660)
            {
                // Detiene al enemigo y lo devuelve a la piscina.
                Detener();

                // Aumenta la puntuación del jugador (esto es un comportamiento adicional en el juego).
                (Application.OpenForms["Form1"] as Form1)?.AumentarPuntuacion(10);
                _pool.LiberarEnemigos(this); //Regtresa el enemigo a la piscina
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PiscinaDeObjetos
{
    public partial class Form1 : Form
    {
        // La piscina de enemigos para reutilizar objetos de tipo Enemigo.
        private PoolDeEnemigos _pool;

        // Temporizador que controla cuándo se generan nuevos enemigos.
        private Timer _spawnTimer;

        private bool _mensajeMostrado = false; // Controla si ya se mostró el mensaje

        // Variable para almacenar y mostrar la puntuación del jugador.
        private int _puntuacion = 0;

        // Propiedad que expone el panel de juego, donde los enemigos y el jugador se mueven.
        public Panel PanelJuego => panelJuego;

        public Form1()
        {
            InitializeComponent();

            // Inicializa la piscina con un máximo de 50 enemigos. El patrón Piscina de Objetos optimiza la creación de enemigos.
            _pool = new PoolDeEnemigos(50);

            // Configura el timer para generar enemigos cada cierto tiempo
            _spawnTimer = new Timer();
            _spawnTimer.Interval = 2000; // Cada 2000 milisegundos (2 segundos)
            _spawnTimer.Tick += timer_Tick; // Método llamado cada vez que el temporizador "marca" el tiempo.
            _spawnTimer.Start(); // Inicia el temporizador.
        }

        // Método que se llama cada vez que el temporizador "marca" un intervalo.
        private void timer_Tick(object sender, EventArgs e)
        {
            try
            {
                // Intenta obtener un enemigo de la piscina.
                var enemigo = _pool.ObtenerEnemigo();

                // Agrega el enemigo al panel de juego para que sea visible.
                panelJuego.Controls.Add(enemigo.Picture);

                // Inicializa la posición del enemigo en la parte superior de la pantalla (el eje Y es 0).
                enemigo.Iniciar(new Point(new Random().Next(0, panelJuego.ClientSize.Width - 50), 0));

                _mensajeMostrado = false;
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Error: {ex.Message}", "Error en la piscina");
            }

            // Llama a la función que verifica si hay colisiones entre los enemigos y el jugador.
            VerificarColisiones();
        }

        // Método para controlar el movimiento del jugador con las teclas de dirección.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int paso = 10; // Velocidad de movimiento
            if (keyData == Keys.Left && playerBox.Left > 0)
            {
                playerBox.Left -= paso; // Mueve a la izquierda
            }
            else if (keyData == Keys.Right && playerBox.Right < panelJuego.ClientSize.Width)
            {
                playerBox.Left += paso; // Mueve a la derecha
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Método para verificar colisiones entre el jugador y los enemigos.
        private void VerificarColisiones()
        {
            // Recorre todos los enemigos actualmente en uso (es decir, los enemigos "ocupados" de la piscina).
            foreach (var enemigo in _pool.GetEnemigosCreados())
            {
                // Muestra en la consola la posición del jugador y del enemigo, útil para depuración.
                Console.WriteLine($"Jugador: Izquierda = {playerBox.Bounds.X} Techo = {playerBox.Bounds.Y} Derecha = {playerBox.Bounds.Right}" +
                    $", Enemigo: Izquierda = {enemigo.Picture.Bounds.X} Fondo = {enemigo.Picture.Bounds.Bottom} Derecha = {enemigo.Picture.Bounds.Right}");

                // Verifica si el fondo del enemigo está tocando el techo del jugador (es decir, si hay una colisión vertical),
                // y si las posiciones en el eje X también coinciden (es decir, si hay una superposición horizontal).
                if (enemigo.Picture.Bounds.Bottom >= playerBox.Bounds.Top && 
                    (enemigo.Picture.Bounds.Left < playerBox.Bounds.Right && 
                    enemigo.Picture.Bounds.Right > playerBox.Bounds.Left))
                {
                    // Si hay una colisión, muestra un mensaje y cierra el juego.
                    MessageBox.Show("Colisión!!! Has perdido", "Fin del juego");
                    Console.WriteLine("Colision"); 
                    Application.Exit(); // Cierra la aplicación.
                    break; // Sale del bucle una vez detectada la colisión.
                }
               
            }

        }

        // Método que aumenta la puntuación del jugador y actualiza el marcador en pantalla.
        public void AumentarPuntuacion(int puntos)
        {
            _puntuacion += puntos;
            lblPuntuacion.Text = $"Puntuación: {_puntuacion}"; // Actualiza la etiqueta de puntuación en la interfaz.
        }
        
    }
}
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gato
{
    class ControlesJuego
    {
        // Campos de la clase
        private LogicaJuego _logicaJuego;
        private FormJugar _formJugar;
        private string _jugadorActual;

        // Constructor de la clase
        public ControlesJuego(FormJugar formJugar)
        {
            _formJugar = formJugar;
            _logicaJuego = new LogicaJuego();
            _jugadorActual = "Jugador 1 (X)";
            formJugar.ActualizarTurno(_jugadorActual);
            AsignarEventos();
        }

        // Asignar el método para manejar los movimientos en el tablero al evento click del botón
        public void AsignarEventos() => _formJugar.BotonClick += ManejarMovimiento;

        // Método para manejar los movimientos en el tablero
        public void ManejarMovimiento(object sender, EventArgs e) 
        {
            // Creación de un elemento boton
            Button boton = sender as Button;

            // Obtener el botón que fue clickeado por el jugador
            (int fila, int columna) = _formJugar.ObtenerCoordenadaBoton(boton.Name);

            // Validar que ese botón este libre
            if (fila != -1 && columna != -1 && _logicaJuego.RealizarMovimiento(fila, columna))
            {
                // Modificaciones al botón seleccionado por el usuario dependiendo del jugador
                boton.BackgroundImage = (_jugadorActual == "Jugador 1 (X)")
                    ? Properties.Resources.X
                    : Properties.Resources.O__1_;

                boton.BackgroundImageLayout = ImageLayout.Stretch;
                boton.Enabled = false;

                // Vaidar si el jugador actual ganó
                if (_logicaJuego.VerificarGanador())
                {
                    // Mensaje de salida cuando el jugador ganó
                    DialogResult respuesta = MessageBox.Show($"¡{_jugadorActual} ganó!\n" +
                       "¿Quieres volver a jugar?", $"{_jugadorActual} Ganó",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    ReiniciarJuego(respuesta); // Llamada al método para reiniciar o terminar el juego vs la Cpu
                }

                // Verificar si es un empate
                else if (_logicaJuego.Empate())
                {
                    DialogResult respuesta = MessageBox.Show("¡Empate!\n" +
                        "¿Quieres volver a jugar?", "Empate",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    ReiniciarJuego(respuesta); // Llamada al método para reiniciar o terminar el juego vs la Cpu
                }
                else
                    CambiarTurno(); // Cambio de turno al siguiente jugador
            }        
        }

        // Método para reiniciar o terminar el juego
        private void ReiniciarJuego(DialogResult respuesta)
        {
            // Validar la respuesta seleccionada 
            if (respuesta == DialogResult.Yes)
            {
                _logicaJuego.InicializarJuego();
                _formJugar.ReiniciarTablero();
                _jugadorActual = "Jugador 1 (X)";
                _formJugar.ActualizarTurno(_jugadorActual);
            }

            else
                _formJugar.VolverAlMenuPrincipal();
        }

        // Método para aplicar el cambio de turno
        private void CambiarTurno()
        {
            _jugadorActual = (_jugadorActual == "Jugador 1 (X)") ? "Jugador 2 (O)" : "Jugador 1 (X)";
            _logicaJuego.CambiarTurno();
            _formJugar.ActualizarTurno(_jugadorActual);
        }
    }
}

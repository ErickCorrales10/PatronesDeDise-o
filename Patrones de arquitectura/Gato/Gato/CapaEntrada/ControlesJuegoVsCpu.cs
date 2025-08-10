using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gato
{
    // Clase para controlar el juego vs la Cpu
    class ControlesJuegoVsCpu
    {
        // Campos de la clase
        private LogicaJuegoCpu _logicaJuego;
        private FormJugadorVsCpu _formJugarCpu;
        private string _jugador = "Jugador 1 (X)";
        private string _cpu = "Cpu (O)";
        private bool _juegoTerminado = false;

        // Constructor de la clase
        public ControlesJuegoVsCpu(FormJugadorVsCpu formJugadorVsCpu)
        {
            _formJugarCpu = formJugadorVsCpu;
            _logicaJuego = new LogicaJuegoCpu();
            AsignarEventos();
        }

        // Asignar el método para manejar los movimientos en el tablero al evento click del botón
        public void AsignarEventos() => _formJugarCpu.BotonClick += ManejarMovimiento;

        // Método para manejar los movimientos en el tablero
        public void ManejarMovimiento(object sender, EventArgs e)
        {
            // Creación de un elemento boton
            Button boton = sender as Button;

            // Obtener el botón que fue clickeado por el jugador
            (int fila, int columna) = _formJugarCpu.ObtenerCoordenadasBoton(boton.Name);

            // Validar que ese botón este libre
            if (_logicaJuego.RealizarMovimiento(fila, columna))
            {
                // Modificaciones al botón seleccionado por el usuario
                boton.BackgroundImage = Properties.Resources.X;
                boton.BackgroundImageLayout = ImageLayout.Stretch;
                boton.Enabled = false;

                // Vaidar si el jugador ganó
                if (_logicaJuego.VerificarGanador())
                {
                    // Mensaje de salida cuando el jugador ganó
                    DialogResult respuesta = MessageBox.Show($"¡{_jugador} ganó!\n" +
                         "¿Quieres volver a jugar?", $"{_jugador} Ganó",
                         MessageBoxButtons.YesNo,
                         MessageBoxIcon.Question);

                    _juegoTerminado = true; // Declaración de que el juego terminó

                    ReiniciarJuego(respuesta); // Llamada al método para reiniciar o terminar el juego vs la Cpu
                }

                // Verificar si es un empate
                else if (_logicaJuego.Empate())
                {
                    // Mensaje de salida al haber un empate
                    DialogResult respuesta = MessageBox.Show("¡Empate!\n" +
                        "¿Quieres volver a jugar?",
                        "Empate",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    _juegoTerminado = true; // Declaración de que el juego terminó
                    ReiniciarJuego(respuesta); // Llamada al método para reiniciar o terminar el juego vs la Cpu
                }

                // Validar si el juego no ha terminado
                if (!_juegoTerminado)
                {
                    _logicaJuego.CambiarTurno(); // Cambio de turno al Cpu

                    (fila, columna) = _logicaJuego.RealizarMovimientoCpu(); // Realizar movimiento de la Cpu

                    _formJugarCpu.ObtenerCoordenadasBotonCpu(fila, columna); // Obtener el botón seleccionado por la Cpu

                    // Validar si la Cpu ganó
                    if (_logicaJuego.VerificarGanador())
                    {
                        // Mensaje de salida si la Cpu ganó
                        DialogResult respuesta = MessageBox.Show($"¡{_cpu} ganó!\n" +
                             "¿Quieres volver a jugar?", $"{_cpu} Ganó",
                             MessageBoxButtons.YesNo,
                             MessageBoxIcon.Question);
                        _juegoTerminado = true; // Definición de que el juego terminó

                        ReiniciarJuego(respuesta); // Llamada al método para reiniciar o terminar el juego vs la Cpu
                    }

                    // Verificar si es un empate
                    else if (_logicaJuego.Empate())
                    {
                        // Mensaje de salida al haber un empate
                        DialogResult respuesta = MessageBox.Show("¡Empate!\n" +
                            "¿Quieres volver a jugar?",
                            "Empate",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        _juegoTerminado = true; // Definición de que el juego terminó

                        ReiniciarJuego(respuesta); // Llamada al método para reiniciar o terminar el juego vs la Cpu
                    }

                    _logicaJuego.CambiarTurno(); // Cambio de turno al Jugador
                }
            }
        }

        // Método para reiniciar o terminar el juego
        private void ReiniciarJuego(DialogResult respuesta)
        {
            // Validar la respuesta seleccionada 
            if (respuesta == DialogResult.Yes)
            {
                _logicaJuego.InicializarJuego();
                _formJugarCpu.ReiniciarTablero();
                _juegoTerminado = false;
            }

            else
                _formJugarCpu.VolverAlMenuPrincipal();
        }

        // Método para aplicar el cambio de turno
        private void CambiarTurno() => _logicaJuego.CambiarTurno();
    }
}

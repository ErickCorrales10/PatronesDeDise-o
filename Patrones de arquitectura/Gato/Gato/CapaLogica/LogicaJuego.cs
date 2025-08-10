using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gato
{
    class LogicaJuego
    {
        // Matriz para representar el tablero
        public char[,] tablero;

        // Propiedad para representar el Jugador
        public char JugadorActual {  get; set; }

        // Constructor de la clase
        public LogicaJuego()
        {
            tablero = new char[3, 3];
            InicializarJuego();
        }

        // Método para inicializar el tablero con todas las posiciones disponibles
        public void InicializarJuego()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tablero[i, j] = '-';

            JugadorActual = 'X'; // Asignación del jugador 1
        }

        // Método para realizar el movimento en el tablero
        public bool RealizarMovimiento(int fila, int columna)
        {
            if (tablero[fila, columna] == '-')
            {
                tablero[fila, columna] = JugadorActual;
                return true;
            }

            return false;
        }

        // Método para cambiar de turno entre los jugadores
        public void CambiarTurno() =>
            JugadorActual = (JugadorActual == 'X') ? 'O' : 'X';

        // Método para verificar si hay un ganador
        public bool VerificarGanador()
        {
            // Verificar filas, columnas y diagonales
            for (int i = 0; i < 3; i++)
            {
                // Verificar filas
                if (tablero[i, 0] == JugadorActual &&
                    tablero[i, 1] == JugadorActual &&
                    tablero[i, 2] == JugadorActual)
                    return true;

                // Verificar columnas
                if (tablero[0, i] == JugadorActual &&
                    tablero[1, i] == JugadorActual &&
                    tablero[2, i] == JugadorActual)
                    return true;
            }

            // Verificar diagonales
            if (tablero[0, 0] == JugadorActual &&
                tablero[1, 1] == JugadorActual &&
                tablero[2, 2] == JugadorActual)
                return true;

            if (tablero[0, 2] == JugadorActual &&
                tablero[1, 1] == JugadorActual &&
                tablero[2, 0] == JugadorActual)
                return true;

            return false; // No hay ganador
        }

        // Método para verificar si hay un empate
        public bool Empate()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (tablero[i, j] == '-')
                        return false; // Hay una celda vacía, no hay empate
             
            return true; // El tablero está lleno y no hay ganador
        }
    }

}

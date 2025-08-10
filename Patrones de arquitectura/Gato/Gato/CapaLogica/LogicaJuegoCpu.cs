using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace Gato
{
    class LogicaJuegoCpu
    {
        // Matriz para representar el tablero
        public char[,] tablero;

        // Propiedad para representar el Jugador
        public char Jugador { get; set; }

        // Propiedad para representar a la Cpu
        public char Cpu { get; set; }

        // Propiedad para representar el turno actual
        public char Turno { get; set; }

        // Constructor de la clase
        public LogicaJuegoCpu()
        {
            tablero = new char[3, 3];
            InicializarJuego();
        }

        // Método para iniciar el tablero con todas las posiciones libres
        public void InicializarJuego()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tablero[i, j] = '-';

            Jugador = 'X';
            Cpu = 'O'; 
            Turno = Jugador; // Definir el primer turno
        }

        // Método para realizar los movimientos en el tablero lógico en el turno del Jugador
        public bool RealizarMovimiento(int fila, int columna)
        {
            if (tablero[fila, columna] == '-')
            {
                tablero[fila, columna] = Turno;
                return true;
            }

            return false;
        }

        // Método para realizar los movimientos en el tablero lógico en el turno de la Cpu
        public (int, int) RealizarMovimientoCpu()
        {
            // Creación de un objeto random
            Random random = new Random();

            // Posición del botón seleccionado
            int filaCpu = random.Next(0, 3);
            int columnaCpu = random.Next(0, 3);

            // Ciclo para repetir hasta encontrar una posición libre
            while (true)
            {
                // Validar que la posición esté libre
                if (tablero[filaCpu, columnaCpu] == '-')
                {
                    tablero[filaCpu, columnaCpu] = Turno;
                    return (filaCpu, columnaCpu);
                }

                // Sino está libre se obtiene otra posición
                else
                {
                    filaCpu = random.Next(0, 3);
                    columnaCpu = random.Next(0, 3);
                }
            }
        }

        // Método para cambiar de turno
        public void CambiarTurno() =>
            Turno = (Turno == 'X') ? 'O' : 'X';

        // Método para verificar si hay un ganador
        public bool VerificarGanador()
        {
            // =============  Jugador ================= //

            // Verificar filas, columnas y diagonales
            for (int i = 0; i < 3; i++)
            {
                // Verificar filas
                if (tablero[i, 0] == Jugador &&
                    tablero[i, 1] == Jugador &&
                    tablero[i, 2] == Jugador)
                    return true;

                // Verificar columnas
                if (tablero[0, i] == Jugador &&
                    tablero[1, i] == Jugador &&
                    tablero[2, i] == Jugador)
                    return true;
            }

            // Verificar diagonales
            if (tablero[0, 0] == Jugador &&
                tablero[1, 1] == Jugador &&
                tablero[2, 2] == Jugador)
                return true;

            if (tablero[0, 2] == Jugador &&
                tablero[1, 1] == Jugador &&
                tablero[2, 0] == Jugador)
                return true;

            // =============  CPU ================= //

            // Verificar filas, columnas y diagonales
            for (int i = 0; i < 3; i++)
            {
                // Verificar filas
                if (tablero[i, 0] == Cpu &&
                    tablero[i, 1] == Cpu &&
                    tablero[i, 2] == Cpu)
                    return true;

                // Verificar columnas
                if (tablero[0, i] == Cpu &&
                    tablero[1, i] == Cpu &&
                    tablero[2, i] == Cpu)
                    return true;
            }

            // Verificar diagonales
            if (tablero[0, 0] == Cpu &&
                tablero[1, 1] == Cpu &&
                tablero[2, 2] == Cpu)
                return true;

            if (tablero[0, 2] == Cpu &&
                tablero[1, 1] == Cpu &&
                tablero[2, 0] == Cpu)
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

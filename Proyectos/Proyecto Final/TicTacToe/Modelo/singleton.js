
// Clase que imlementa el patrón Singleton 
class EstadoJuego {

    // Constructor de la clase
    constructor() {
        // Verifica si existe la instancia única de la clase
        if (EstadoJuego.instancia)
            return EstadoJuego.instancia;
        
        // Inicializa los atributos de la clase
        this.tablero = Array(9).fill(null) // Tablero 3x3 vacío
        this.jugadorActual = 'X' // Jugador actual en turno
        this.ganador = null // Ganador
        EstadoJuego.instancia = this; // Guardar la instancia
    }

    // Método estático para obtener la instancia de la clase
    static obtenerInstancia() {
        // Crea una nueva instancia si no existe la instancia única
        if (!EstadoJuego.instancia)
            EstadoJuego.instancia = new EstadoJuego();
        
        return EstadoJuego.instancia;
    }

    // Reinicia el juego
    reiniciarJuego() {
        this.tablero = Array(9).fill(null)
        this.jugadorActual = 'X'
        this.ganador = null

        return confirm('¿Desea reiniciar el juego?')
    }

    // Método para realizar un movimiento en el tablero
    realizarMovimiento(posicion) {
        // Verifica si la posición es válida
        if (this.tablero[posicion] === null) {
            // llena la casilla con el valor del jugador en turno
            this.tablero[posicion] = this.jugadorActual;
            this.verificarGanador() // Verifica si hay un ganador
        }
    } 

    // Método para verificar si hay un ganador en el tablero
    verificarGanador() {

        // Combinaciones ganadoras del tablero de 3x3 en horizontal, vertical y diagonal
        const combinacionesGanadoras = [
            [0, 1, 2], [3, 4, 5], [6, 7, 8], // Filas
            [0, 3, 6], [1, 4, 7], [2, 5, 8], // Columnas
            [0, 4, 8], [2, 4, 6] // Diagonales
        ];
        
        // Itera sobre las combinaciones ganadoras del tablero
        for (let combinacion of combinacionesGanadoras) {
            const [a, b, c] = combinacion
            if (this.tablero[a] && 
                this.tablero[a] === this.tablero[b] && 
                this.tablero[a] === this.tablero[c]
                ) {
                    this.ganador = this.tablero[a] // Regresa 'X' o 'O'
                    break
            }
        }
    }

    // Método para verificar si el juego termino en empate
    esEmpate() {
        const tableroLleno = this.tablero.every(casilla => casilla === 'X' || casilla === 'O')        
        return tableroLleno
    }

    // Método para obtener el jugador actual en turno
    obtenerJugadorActual() {
        return this.jugadorActual;
    }

    // Método para cambiar el turno
    actualizarTurno() {
        this.jugadorActual = (this.jugadorActual === 'X') ? 'O' : 'X';
    }
}

module.exports = EstadoJuego
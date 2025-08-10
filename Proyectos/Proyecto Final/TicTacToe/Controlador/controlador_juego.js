
// Clase para controlar el juego de 1 vs 1
class ControladorJuego {

    // Constructor de la clase controlador
    constructor(estadoJuego, jugador1, jugador2, decorador) {
        this.estadoJuego = estadoJuego
        this.jugador1 = jugador1
        this.jugador2 = jugador2
        this.decorador = decorador
        this.turnoActual = jugador1
    }

    // Método para iniciar con el juego
    iniciar() {
        // Campos del método
        const casillas = document.querySelectorAll('.celda')
        const btnReiniciar = document.getElementById('reiniciar')

        // Evento para cada casilla del tablero
        casillas.forEach((celda, posicion) => {
            celda.addEventListener('click', () => this.manejarMovimiento(posicion))
        })

        // Evento para reiniciar el juego
        btnReiniciar.addEventListener('click', () => {
            if (this.decorador.reiniciarJuego()) {
                this.actualizarTablero()
                this.turnoActual = this.jugador1
            }
            else
                window.location.href = '../Vista/tic_tac_toe.html' 
        })

        this.actualizarTablero() // Actualizar el tablero
    }

    // Método para manejar los movimientos
    manejarMovimiento(posicion) {
        // Movimiento del jugador 1 o 2 según el turno actual
        const movimientoValido = this.turnoActual.realizarMovimiento(this.estadoJuego.tablero, posicion)

        // Actualizar el tablero según el resultado del movimiento y verificar si hay ganador o empate
        if (movimientoValido != null) {
            this.decorador.realizarMovimiento(movimientoValido)
            this.actualizarTablero()

            // Verificar si hay ganador o empate según el estado del juego actualizado
            if (this.estadoJuego.ganador) {
                setTimeout(() => {
                    if (this.estadoJuego.ganador === 'X')
                        this.decorador.mostrarMensaje(`El ganador es Jugador 1 (${this.estadoJuego.ganador})!`)
                    else
                        this.decorador.mostrarMensaje(`El ganador es Jugador 2 (${this.estadoJuego.ganador})!`) 
                    this.juegoTerminado()
                }, 100)
            } else if (this.estadoJuego.esEmpate()) {
                setTimeout(() => {
                    this.decorador.mostrarMensaje('Es un empate!')
                    this.juegoTerminado()
                }, 100)
            } else 
                this.actualizarTurno()
        }
    }

    // Método para terminar el juego
    juegoTerminado() {
        this.actualizarTablero() // Actualizar el tablero

        // Reiniciar el juego según el resultado de la acción de reiniciar
        if (this.decorador.reiniciarJuego()) {
            this.actualizarTablero()
            this.turnoActual = this.jugador1
        } else
            window.location.href = '../Vista/tic_tac_toe.html'
    }

    // Método para actualizar el turno actual
    actualizarTurno() {
        this.turnoActual = (this.turnoActual === this.jugador1) ? this.jugador2 : this.jugador1
        this.decorador.actualizarTurno() // Modificar la interfaz con el dato del usuario actual
    }

    // Método para actualizar el tablero según el estado del juego actualizado
    actualizarTablero() {
        const casillas = document.querySelectorAll('.celda')
        casillas.forEach((celda, posicion) => {
            celda.textContent = this.estadoJuego.tablero[posicion]
        })
    }
}

module.exports = ControladorJuego
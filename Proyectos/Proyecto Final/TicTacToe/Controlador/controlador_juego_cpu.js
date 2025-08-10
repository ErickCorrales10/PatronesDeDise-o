
// Clase para controlar el juego de 1 vs CPU
class ControladorJuegoCpu {

    // Constructor de la clase controlador
    constructor(estadoJuego, jugador, cpu, decorador) {
        this.estadoJuego = estadoJuego
        this.jugador = jugador
        this.cpu = cpu
        this.decorador = decorador
    }

    // Método para iniciar la clase de controlador de la cpu
    iniciar() {
        // Obtener las casillas del tablero, el botón de reiniciar y el turno en la IU
        const casillas = document.querySelectorAll('.celda')
        const btnReiniciar = document.getElementById('reiniciar')
        document.getElementById('turno-jugador').innerHTML = ''

        // Agregar el evento click a las casillas del tablero
        casillas.forEach((celda, posicion) => {
            celda.addEventListener('click', () => this.manejarMovimiento(posicion))
        })

        // Agregar el evento click al botón de reiniciar
        btnReiniciar.addEventListener('click', () => {
            if (this.decorador.reiniciarJuego())
                this.actualizarTablero()
            else
                window.location.href = '../Vista/tic_tac_toe.html' 
        })

        this.actualizarTablero() // Actualizar el tablero
    }

    // Método para manejar los movimientos del jugador y de la cpu
    manejarMovimiento(posicion) {
        // Movimiento del jugador
        const movimientoValido = this.jugador.realizarMovimiento(this.estadoJuego.tablero, posicion)

        // Verificar que el movimiento sea válido
        if (movimientoValido != null) {
            this.decorador.realizarMovimiento(movimientoValido)
            this.actualizarTablero() // Actualizar el tablero

            // Verificar si hay un ganador o si es un empate
            if (this.estadoJuego.ganador) {
                setTimeout(() => {
                    this.decorador.mostrarMensaje(`El ganador es Jugador (${this.estadoJuego.ganador})!`)
                    this.juegoTerminado() // Llamada al método par terminar el juego
                }, 100)
                return // Terminamos para que la CPU no haga su movimiento
            } else if (this.estadoJuego.esEmpate()) {
                setTimeout(() => {
                    this.decorador.mostrarMensaje('Es un empate!')
                    this.juegoTerminado() // Llamada al método par terminar el juego
                }, 100)
                return // Terminamos para que la CPU no haga su movimiento
            }
        } else {
            return // Movimiento inválido
        }

        // Actualizar el turno 
        this.decorador.actualizarTurno()

        // Movimiento de la cpu
        const movimientoValidoCpu = this.cpu.realizarMovimiento(this.estadoJuego.tablero)

        // Verificar que el movimiento sea válido
        if (movimientoValidoCpu != null) {
            this.decorador.realizarMovimientoCpu(movimientoValidoCpu)
            this.actualizarTablero() // Actualizar el tablero

            // Verificar si hay un ganador o si es un empate
            if (this.estadoJuego.ganador) {
                setTimeout(() => {
                    this.decorador.mostrarMensaje(`El ganador es CPU (${this.estadoJuego.ganador})!`)
                    this.juegoTerminado() // Llamada al método para terminar el juego
                }, 100)
            } else if (this.estadoJuego.esEmpate()) {
                setTimeout(() => {
                    // this.actualizarTablero() // Actualizar tablero
                    this.decorador.mostrarMensaje('Es un empate!')
                    this.juegoTerminado() 
                }, 100)
            }
        }

        this.decorador.actualizarTurno() // Actualizar el turno
    }

    // Método para terminar el juego y volver al inicio
    juegoTerminado() {
        this.actualizarTablero() // Actualizar el tablero

        // Verificar si se reinicia el juego
        if (this.decorador.reiniciarJuego())
            this.actualizarTablero()
        else
            window.location.href = '../Vista/tic_tac_toe.html'
    }

    // Método para actualizar el tablero en la IU
    actualizarTablero() {
        const casillas = document.querySelectorAll('.celda')
        casillas.forEach((celda, posicion) => {
            celda.textContent = this.estadoJuego.tablero[posicion]
        })
    }
}

module.exports = ControladorJuegoCpu
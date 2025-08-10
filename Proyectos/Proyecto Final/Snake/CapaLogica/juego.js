
// Clase para manejar el juego
class Juego {

    // Constructor de la clase juego
    constructor(estadoJuego, tablero, serpiente, comida) {
        this.estadoJuego = estadoJuego
        this.tablero = tablero
        this.serpiente = serpiente
        this.comida = comida
        this.intervalo = null
        this.controlEntrada = null
        this.puntaje = 0
    }

    // Asignar el control de entrada al juego
    asignarControlEntrada(controlEntrada) {
        this.controlEntrada = controlEntrada
    }

    // Iniciar el juego
    iniciar() {
        // Dibujar el tablero del juego cada 100 milisegundos
        this.intervalo = setInterval(
            () => this.actualizar(), 
            100
        )       
    }

    // Detener el juego
    detener() {
        clearInterval(this.intervalo)
    }

    // Método para reiniciar el juego
    reiniciar() {
        this.puntaje = 0
        this.tablero.limpiarTablero()
        this.estadoJuego.serpiente.nuevaSerpiente()
        this.estadoJuego.generarComida()
        this.estadoJuego.actualizarPuntaje(this.puntaje)
    }

    // Método para actualizar el estado del juego y el tablero
    actualizar() {
        // Actualizar el estado del juego y el tablero
        this.estadoJuego.serpiente.mover()
        this.puntaje++
        this.estadoJuego.actualizarPuntaje(this.puntaje)

        // Obtener la cabeza de la serpiente
        const cabeza = this.estadoJuego.serpiente.obtenerCabeza()

        // Verificar si la cabeza de la serpiente colisiona con los bordes del tablero o contra su propia serpiente  (o comida)
        if (this.estadoJuego.colisionBordes(cabeza) ||
            this.estadoJuego.colisionMismaSerpiente(cabeza)) {
            let respuesta = confirm(
                `Has perdido\n
                - Puntaje: ${this.puntaje}\n
                ¿Quieres volver a jugar?`
            )

            if (!respuesta) {
                this.detener()
                window.location.href = "../MenuPrincipal/menu.html"
                return
            } else
                this.reiniciar()
        }

        // Verificar si la cabeza de la serpiente colisiona con la comida
        if (this.estadoJuego.colisionComida(cabeza)) {
            this.puntaje += 10
            this.estadoJuego.serpiente.crecer()
            this.estadoJuego.generarComida()
        }
        
        // Actualizar el tablero
        this.tablero.limpiarTablero()
        this.estadoJuego.serpiente.dibujar(this.estadoJuego.serpiente, this.tablero)
        this.comida.dibujarComida(this.estadoJuego.comida) // Dibujar la comida
    }

    // Método para cambiar la dirección de la serpiente
    cambiarDireccion(direccion) {
        this.estadoJuego.serpiente.cambiarDireccion(direccion)
    }
}

module.exports = Juego
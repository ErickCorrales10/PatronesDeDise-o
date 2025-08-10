// Importar los módulos necesarios para la clase
const EstadoJuego = require('./estado_juego.js')
const EstadoProgreso = require('./estado_progreso.js')

// Definir la clase EstadoEspera que hereda de EstadoJuego
class EstadoEspera extends EstadoJuego {

    // Método para manejar el juego en el estado actual
    manejarEstado(juego) {
        console.log('Juego en espera de que el jugador selecciona una carta')
        juego.generarCartas()
    }

    // Método para cambiar el estado del juego
    cambiarEstado(juego) {
        juego.estadoActual = new EstadoProgreso()
    }
}

module.exports = EstadoEspera
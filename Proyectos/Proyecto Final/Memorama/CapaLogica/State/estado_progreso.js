// Importar los módulos necesarios para la clase
const EstadoFinalizado = require('./estado_finalizado.js')
const EstadoJuego = require('./estado_juego.js')

// Clase que representa el estado de juego en progreso
class EstadoProgreso extends EstadoJuego {
    
    // Método para manejar el juego en el estado actual
    manejarEstado(juego) {
        console.log('Juego en progreso, encontrar parejas de cartas')
    }

    // Método para cambiar el estado del juego
    cambiarEstado(juego) {
        juego.estadoActual = new EstadoFinalizado()
    }
}

module.exports = EstadoProgreso
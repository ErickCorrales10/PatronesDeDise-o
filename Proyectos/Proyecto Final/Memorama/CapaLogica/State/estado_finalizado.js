// Importar los módulos necesarios para la clase
const EstadoJuego = require('./estado_juego.js')

// Clase para el estado finalizado del juego
class EstadoFinalizado extends EstadoJuego {

    // Método para manejar el juego en el estado actual
    manejarEstado(juego) {
        console.log('Juego Finalizado')
    }

    // Método para cambiar el estado del juego
    cambiarEstado(juego) {
        console.log('No hay más estados por establecer')
    }
}

module.exports = EstadoFinalizado;
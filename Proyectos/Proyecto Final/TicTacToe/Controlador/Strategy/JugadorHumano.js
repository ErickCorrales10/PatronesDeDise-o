// Importa la clase conla "interfaz" del patrón strategy
const EstrategiaJugador = require('./strategy')

// Define la clase que implementa la "interfaz" del patrón strategy para el jugador
class JugadorHumano extends EstrategiaJugador {

    // Método para realizar los movimientos en el tablero del jugador
    realizarMovimiento(tablero, posicion) {

        // Valida que la posición en el tablero esté vacía y devuelve la posición para realizar el movimiento
        if (tablero[posicion] === null)
            return posicion // Movimiento válido
        
        return null // Movimiento inválido
    }
}

module.exports = JugadorHumano
// Importa la clase conla "interfaz" del patrón strategy
const EstrategiaJugador = require('./strategy')

// Define la clase que implementa la "interfaz" del patrón strategy para la CPU
class JugadorCpu extends EstrategiaJugador {

    // Método para realizar los movimientos en el tablero de la CPU
    realizarMovimiento(tablero) {
        // Movimiento aleatorio
        const movimientosValidos = tablero
        .map((casilla, indice) => (casilla === null ? indice : null))
        .filter(indice => indice !== null)

        // Valida que haya movimientos válidos en el tablero y realiza un movimiento aleatorio en caso afirmativo
        if (movimientosValidos.length > 0) {
            const movimiento = movimientosValidos[Math.floor(Math.random() * movimientosValidos.length)]
            return movimiento
        }
        console.log('No hay movimientos validos disponibles pra la CPU')
        return null
    }
}

module.exports = JugadorCpu
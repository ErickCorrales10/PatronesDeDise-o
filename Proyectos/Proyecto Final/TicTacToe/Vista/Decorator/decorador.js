
// "Interfaz" para aplicar el patrón Decorator
class Juego {

    // Método para realizar un movimiento
    realizarMovimiento(posicion) {
        throw new Error('Este método debe ser implementado')
    }

    // Método para realizar un movimiento de la CPU
    realizarMovimientoCpu(posicion) { 
        throw new Error('Este método debe ser implementado')
    }

    // Método para mostrar un mensaje
    mostrarMensaje(mensaje) {
        throw new Error('Este método debe ser implementado')
    }

    // Método para reiniciar el juego
    reiniciarJuego() {
        throw new Error('Este método debe ser implementado')
    }

    // Método para actualizar el turno del jugador
    actualizarTurno() {
        throw new Error('Este método debe ser implementado')    
    }
}

module.exports = Juego;
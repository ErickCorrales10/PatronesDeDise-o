
// Clase para definir la 'interfaz' del patrón strategy
class EstrategiaJugador {
    // Método para ser implementado por las clases
    realizarMovimiento(tablero, posicion) {
        throw new Error('Este método debe ser implementado por subclases')
    }
}

module.exports =  EstrategiaJugador
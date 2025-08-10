// "Interfaz" para utilizar el patrón State
class EstadoJuego {
    // Métodos que deben ser implementados por las clases
    manejarEstado(juego) {
        throw new Error('Este método debe ser implementado')
    }

    cambiarEstado(juego) {
        throw new Error('Este método debe ser implementado')
    }
}

module.exports = EstadoJuego
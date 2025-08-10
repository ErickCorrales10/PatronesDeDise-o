// Importar el módulo necesario para la clase
const Command = require('./comando.js')

// Clase para cambiar la dirección del jugador en el juego
class CambiarDireccion extends Command {

    // Constructor de la clase CambiarDireccion
    constructor(juego, direccion) {
        super()
        this.juego = juego
        this.direccion = direccion
    }

    // Método que ejecuta la acción de cambiar la dirección del jugador
    ejecutar() {
        this.juego.cambiarDireccion(this.direccion)
    }
}

module.exports = CambiarDireccion
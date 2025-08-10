// Importa el módulo necesario para la clase
const CambiarDireccion = require("./cambiar_direccion")

// Clase para controlar el input del juego
class ControlEntrada {

    // Constructor de la clase controlador
    constructor(juego) {
        this.juego = juego
        this.comandos = {} // En este objeto se alamcenan los comandos
        this.configurarTeclado()
    }

    // Método para registrar comandos
    registrarComando(accion, comando) {
        this.comandos[accion] = comando
    }

    // Método para ejecutar comandos del controlador del input del juego
    ejecutarComando(accion) {
        if (this.comandos[accion])
            this.comandos[accion].ejecutar()
    }

    // Método para configurar los comandos del teclado
    configurarTeclado() {
        // Registrar los comandos en el objeto comandos
        this.registrarComando('Arriba', new CambiarDireccion(this.juego, 'Arriba'))
        this.registrarComando('Abajo', new CambiarDireccion(this.juego, 'Abajo'))
        this.registrarComando('Izquierda', new CambiarDireccion(this.juego, 'Izquierda'))
        this.registrarComando('Derecha', new CambiarDireccion(this.juego, 'Derecha'))

        // Agregar el evento de teclado para ejecutar comandos cuando se presionan las teclas correspondientes
        window.addEventListener('keydown', (event) => {
            switch (event.key) {
                case 'ArrowUp': 
                    this.ejecutarComando("Arriba")
                    break
                case 'ArrowDown': 
                    this.ejecutarComando("Abajo")
                    break
                case 'ArrowLeft':
                    this.ejecutarComando("Izquierda")
                    break
                case 'ArrowRight':
                    this.ejecutarComando("Derecha")
                    break
            }
        })
    }
}

module.exports = ControlEntrada
const Juego = require("./decorador")


// Clase que implementa la "interfaz" para el patrón Decorator
class DecoradorJuego extends Juego {

    // Constructor de la clase
    constructor(juego) {
        super() // Llamada al cosntructor de la clase padre
        this.juego = juego
    }

    // Método para realizar un movimiento en el tablero
    realizarMovimiento(posicion) {
        this.juego.realizarMovimiento(posicion)
        let movimiento = document.getElementById('movimientos')

        // Decoración para mostrar el movimiento en la IU
        if (movimiento.innerHTML === '') {
            movimiento.style.display = 'block'
            movimiento.innerHTML = `Movimiento realizado en la posición ${posicion}<br><br>`
            console.log(`Movimiento realizado en posición ${posicion}`)
        } else {
            movimiento.innerHTML += `Movimiento realizado en la posición ${posicion}<br><br>`
            console.log(`Movimiento realizado en posición ${posicion}`)
        }
    }

    // Método para realizar un movimiento de la CPU en el tablero
    realizarMovimientoCpu(posicion) {
        this.juego.realizarMovimiento(posicion)

        // Decoración para mostrar el movimiento generado en el IU
        let movimiento = document.getElementById('movimientos')
        movimiento.innerHTML += `Movimiento realizado en la posición ${posicion}<br><br>`
        document.getElementById('turno-jugador').style.display = 'none'
    }


    // Método para mostrar un mensaje en el IU
    mostrarMensaje (mensaje) {
        alert(mensaje)
        console.log(`Mostrando mensaje: ${mensaje}`)
    }

    // Método para reiniciar el juego
    reiniciarJuego() {
        let respuesta = this.juego.reiniciarJuego()

        // Decoración para el reinicio del juego
        if (respuesta) {
            let movimientos = document.getElementById('movimientos')
            let turno = document.getElementById('turno-jugador')
            movimientos.innerHTML = ''
            movimientos.style.display = 'none'
            turno.innerHTML = 'Turno: Jugador 1 (X)'
        }

        return respuesta
    }

    // Método para actualizar el turno del jugador en la IU y en la lógica
    actualizarTurno() {
        let turno = document.getElementById('turno-jugador')

        // Decoración para mostrar el jugador actual en la interfaz
        turno.innerHTML = (this.juego.obtenerJugadorActual() === 'X') 
                            ? 'Turno: Jugador 2 (O)' 
                            : 'Turno: Jugador 1 (X)'

        this.juego.actualizarTurno() // Llamada al método para actualizar al jugador en la lógica del programa
    }
}

module.exports = DecoradorJuego

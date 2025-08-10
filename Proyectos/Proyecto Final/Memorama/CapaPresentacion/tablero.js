// Importar las clases necesarias para la clase
const ManejarLogica = require('../CapaLogica/manejar_logica.js')

// Clase que representa el tablero del juego
class Tablero {

    // Constructor de la clase Tablero
    constructor(cartasMezcladas, tablero, juego) { 
        this.cartasMezcladas = cartasMezcladas
        this.tablero = tablero
        this.logica = new ManejarLogica(juego)
        this.parejasEncontradas = 0
        this.juego = juego
        this.juegoIniciado = false
    }

    // Método para crear y asignar el evento click a las cartas en el tablero
    dibujarCartas() {
        // Dibujar las cartas en el tablero
        this.cartasMezcladas.forEach((carta) => {
            const elementoCarta = document.createElement('div')
            elementoCarta.className = 'carta oculta'
            elementoCarta.dataset.idCarta = carta.flyweight.image

            // Evento de clic para mostrar la carta
            elementoCarta.addEventListener('click', () => {
                // Verificar si es la primer carta en ser clickeada
                if (!this.juegoIniciado) { 
                    this.juego.estadoActual.cambiarEstado(this.juego)
                    this.juego.estadoActual.manejarEstado(this.juego)
                    this.juegoIniciado = true
                }
                if (elementoCarta.classList.contains('oculta')) 
                    this.logica.manejarClick(carta, elementoCarta) // Manejar las instrucciones al hacer click en una carta
                
            })
            
            this.tablero.appendChild(elementoCarta) // Agregar la carta al tablero
        })
    }

    // Método para limpiar el tablero
    limpiarTablero() {
        this.tablero.innerHTML = ''
    }
}

module.exports = Tablero
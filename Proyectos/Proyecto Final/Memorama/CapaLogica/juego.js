// Importar los módulos necesarios para el funcionamiento de la clase
const EstadoEspera = require('../CapaLogica/State/estado_espera.js')
const EstadoFinalizado = require('./State/estado_finalizado.js')
const FlyweightFactory = require('../CapaDatos/Flyweight/flyweight_factory.js')
const Tablero = require('../CapaPresentacion/tablero.js')
const Carta = require('../CapaDatos/Prototype/carta.js')

// Clase para inciar el juego
class Juego {
    // Constructor para iniciar el juego con el estado inicial de espera, el tablero,
    // el contenedor del tiempo y el reloj
    constructor(tablero, contenedorTiempo, reloj) {
        this.estadoActual = new EstadoEspera()
        this.tablero = tablero
        this.contenedorTiempo = contenedorTiempo
        this.reloj = reloj
        this.tiempoRestante = 60
        this.factoryFlyweight = new FlyweightFactory()
        this.intervalo = null
        this.objetoTablero = null
    }

    // Método para iniciar el juego
    iniciar() {
        this.estadoActual.manejarEstado(this)
    }

    // Método para generar las cartas 
    generarCartas() {
        // Crear las 10 cartas
        const cartasUnicas = Array.from(
            {length: 12},
            (_, i) => {
                const flyweight = this.factoryFlyweight.obtenerCarta(
                    `../Assets/carta${i+1}.jpg`
                )
                return new Carta(flyweight, Math.random() * 700, Math.random() * 400)
            }
        )

        // Duplicar las cartas con el patrón Prototype
        const cartas = cartasUnicas.flatMap(
            (carta) => [carta, carta.clone()]
        )

        // Mezclar cartas
        const cartasMezcladas = cartas.sort(() => Math.random() - 0.5)

        // Dibujar las cartas en el tablero
        this.objetoTablero = new Tablero(cartasMezcladas, this.tablero, this)
        this.objetoTablero.dibujarCartas()

        // Iniciar el cronómetro
        this.iniciarCronometro()
    }

    // Método para manejar cuando se ganó
    juegoGanado() {
        const respuesta = confirm('Has ganado!!!\n' +
            '¿Quieres volver a jugar?')

        if (!respuesta) {
            this.estadoActual.cambiarEstado(this)
            this.estadoActual.manejarEstado(this)
            window.location.href = '../MenuPrincipal/menu.html'
        }
        else {
            this.estadoActual.cambiarEstado(this)
            this.estadoActual.manejarEstado(this)
            this.reiniciar()
        }
    }

    // Método para manejar el temporizador en el juego
    iniciarCronometro() {

        // Detener el cronómetro anterior si existe
        if (this.intervalo)
            clearInterval(this.intervalo)

        // Inicia el cronómetro
        this.reloj.textContent = `Tiempo Restante: ${this.tiempoRestante} segundos`
        this.intervalo = setInterval(() => {
            this.reloj.textContent = `Tiempo Restante: ${--this.tiempoRestante} segundos`
            
            // Manejar el estado cuando se acaba el tiempo
            if (this.tiempoRestante < 0) {
                clearInterval(this.intervalo)

                const respuesta = confirm(
                    'Has perdido!\n' +
                    '¿Quieres volverlo a intentar?'
                )

                if (!respuesta) {
                    this.cambiarEstado(new EstadoFinalizado())
                    this.manejarEstado()
                    window.location.href = '../MenuPrincipal/menu.html'
                }
                else
                    this.reiniciar()
            }
        }, 1000)
    }

    // Método para reiniciar el juego
    reiniciar() {
        this.objetoTablero.limpiarTablero()
        this.tiempoRestante = 60
        this.objetoTablero = null
        this.estadoActual = new EstadoEspera()
        if (this.intervalo != null)
            clearInterval(this.intervalo)
        this.iniciar()
    }
}

module.exports = Juego
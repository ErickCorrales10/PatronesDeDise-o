// Importa los módulos necesarios para la clase
const LogicaSerpiente = require('../CapaLogica/Composite/logica_serpiente.js')
const FabricaComida = require('../CapaLogica/FactoryMethod/fabrica_comida.js')

// Clase para el estado del juego 
class EstadoJuego {

    // Constructor que inicializa el estado del juego con el canvas y el puntaje inicial
    constructor(canvas, puntaje) {
        this.canvas = canvas
        this.puntaje = puntaje
        this.radioColision = 20
        this.serpiente = new LogicaSerpiente() // Creación del objeto Serpiente

        // Ciclo para crear y dibujar una objeto comida en el tablero
        while (true) {
            this.comida = FabricaComida.crearComida()

            if (this.comida.x < canvas.width - 10 &&
                this.comida.x > 10 &&
                this.comida.y < canvas.height - 10 &&
                this.comida.y > 10)
                break
        }
    }

    // Método para manejar la colisión con la comida
    colisionComida(cabeza) {
        // Calcular la distancia cuadrada entre los centros de la cabeza y la comida
        const dx = cabeza.x - this.comida.x
        const dy = cabeza.y - this.comida.y
        const distancia = Math.sqrt(dx * dx + dy * dy)

        return distancia < this.radioColision // Regresa si hubo colisión o no
    }

    // Método para manejar la colisión con los bordes del tablero
    colisionBordes(cabeza) {
        // Verificar la posición de la cabeza
        if (cabeza.x < 0 ||
            cabeza.x >= this.canvas.width ||
            cabeza.y < 0 ||
            cabeza.y >= this.canvas.height)
            return true
    }

    // Método para generar una nueva comida en el tablero
    generarComida() {
        // Obtener la serpiente completa
        const segmentosSerpiente = this.serpiente.obtenerSegmentos()
        let comidaSobreSerpiente = true

        // Ciclo para evitar que se genere la comida sobre la serpiente
        do {
            
            // Crear la comida con el patrón Factory Method
            this.comida = FabricaComida.crearComida()

            // Verifica si la comida se generó sobre la serpiente
            if (this.comida.x < canvas.width - 10 &&
                this.comida.x > 10 &&
                this.comida.y < canvas.height - 10 &&
                this.comida.y > 10)
                    comidaSobreSerpiente = segmentosSerpiente.some(
                        segmento => 
                            segmento.x === this.comida.x && 
                            segmento.y === this.comida.y
            )

        } while (comidaSobreSerpiente)

    }

    // Método para actualizar el puntaje del juego
    actualizarPuntaje(puntaje) {
        this.puntaje.innerHTML = `Puntaje: ${puntaje + 1}`
    }

    // Método para manejar la colisión con la serpiente
    colisionMismaSerpiente(cabeza) {
        // Obtener el array con la serpiente completa
        for (let i = 1; i < this.serpiente.segmentos.length; i++) {
            const segmento = this.serpiente.segmentos[i]

            // Verifica si la cabeza de la serpiente coincide con cualquier otro segmento
            if (cabeza.x === segmento.x && cabeza.y === segmento.y) 
                return true
        }

        return false
    }
}

module.exports = EstadoJuego
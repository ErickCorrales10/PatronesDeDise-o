// Importar el módulo necesario para la clase
const CartaInterfaz = require('./carta_interfaz')

// Clase para generar una carta
class Carta extends CartaInterfaz {

    // Constructor de la clase Carta
    constructor(flyweight, x, y) {
        super()  // Llama al constructor de la clase padre (CartaInterfaz)
        this.flyweight = flyweight // El objeto compartido
        this.x = x
        this.y = y
        this.volteada = false
    }

    // Método para voltear la carta (lógica)
    voltear() {
        this.volteada = !this.volteada
    }

    // Método para obtener la imagen de la carta (lógica)
    get image() {
        return this.volteada 
        ? this.flyweight.image
        : ''
    }

    // Método para clonar la carta
    clone() {
        return new Carta(this.flyweight, this.x, this.y)
    }
}

module.exports = Carta
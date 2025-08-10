// Clase para utilizar el patrón Flyweight
class FlyweightFactory {
    // Constructor de la clase
    constructor() {
        this.flyweights = {} // Objeto que contendrá a los flyweights
    }

    // Obtener el flyweight
    obtenerCarta(image) {
        if (!this.flyweights[image])
            this.flyweights[image] = { image }
        
        return this.flyweights[image]
    }
}

module.exports = FlyweightFactory
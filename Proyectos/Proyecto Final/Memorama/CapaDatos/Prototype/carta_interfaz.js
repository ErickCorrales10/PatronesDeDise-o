
// "Interfaz" para utilizar el patrón Prototype
class CartaInterfaz {

    // Método para clonar la carta
    clone() {
        throw new Error('Este método debe de ser implement')
    }
}

module.exports = CartaInterfaz
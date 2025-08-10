
// "Interfaz" para utilizar el patrón FactoryMethod
class Comida {

    // Método que debe ser implementado por las clases
    static crearComida() {
        throw new Error('Este método debe de ser implementado')
    }

}

module.exports = Comida;
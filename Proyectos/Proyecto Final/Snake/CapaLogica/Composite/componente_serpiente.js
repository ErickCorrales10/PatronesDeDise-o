
// "Interfaz" para utilizar el patrón Composite
class ComponenteSerpiente {

    // Métodos abstractos para la interfaz
    dibujar(serpiente) {
        throw new Error('El método debe ser implementado')
    }
}

module.exports = ComponenteSerpiente
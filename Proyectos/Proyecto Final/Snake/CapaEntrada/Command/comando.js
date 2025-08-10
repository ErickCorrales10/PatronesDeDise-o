
// "Interfaz" para usar el patrón Command
class Command {

    // Método para ser implementado por las clases hijas
    execute() {
        throw new Error('Método execute() de la clase Command debe ser implementado')
    }
}

module.exports = Command
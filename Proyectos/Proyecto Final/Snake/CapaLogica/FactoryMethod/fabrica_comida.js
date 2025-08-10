
// Importar los módulos necesarios para la clase
const Comida = require('./comida.js')

// Clase que implementa la fabrica de comida
class FabricaComida extends Comida {
    // Método para crear la comida a partir de la fábrica
    static crearComida() {
        const colores = [
            'red', 
            'green', 
            'yellow', 
            'purple', 
            'black', 
            'blue', 
            'white'
        ]
        
        // Crear la comida con los parámetros aleatorios
        return {
            x: Math.floor(Math.random() * 700),
            y: Math.floor(Math.random() * 400),
            color: colores[Math.floor(Math.random() * colores.length)]
        }
    }
}

module.exports = FabricaComida
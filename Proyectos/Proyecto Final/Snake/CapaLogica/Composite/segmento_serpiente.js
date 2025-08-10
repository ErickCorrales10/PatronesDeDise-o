// Importar los módulos necesarios para la clase
const ComponenteSerpiente = require('../Composite/componente_serpiente.js')
const DibujarSerpiente = require('../../CapaPresentacion/dibujarSerpiente.js')

// Clase para crear los segmentos de la serpiente (hoja)
class SegmentoSerpiente extends ComponenteSerpiente{
    // Constructor de la clase
    constructor(x, y) {
        super()
        this.x = x
        this.y = y
    }
    
    // Método para dibujar la serpiente en el tablero
    dibujar(serpiente, tablero) {
        const dibujarSerpiente = new DibujarSerpiente(tablero)
        dibujarSerpiente.dibujarSerpiente(serpiente)
    }
}

module.exports = SegmentoSerpiente
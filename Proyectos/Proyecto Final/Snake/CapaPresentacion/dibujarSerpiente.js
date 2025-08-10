
// Clase para dibujar una serpiente
class DibujarSerpiente {

    // Constructor que recibe el tablero en el que dibujará la serpiente
    constructor(tablero) {
        this.tablero = tablero
    }

    // Método para dibujar la serpiente en el tablero
    dibujarSerpiente(serpiente) {
        // Implementación para dibujar la serpiente en el tablero
        serpiente.segmentos.forEach(segmento => {
            this.tablero.dibujarSerpiente(
                segmento.x, 
                segmento.y, 
                'blue')
        })
    }
}

module.exports = DibujarSerpiente
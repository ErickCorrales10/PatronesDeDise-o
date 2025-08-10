// Clase para dibujar el tablero en la IU
class Tablero {

    // Constructor de la clase
    constructor(canvas, contexto) {
        this.canvas = canvas
        this.contexto = contexto
    }

    // Limpiar el tablero
    limpiarTablero() {
        this.contexto.clearRect(0, 0, this.canvas.width, this.canvas.height)
    }

    // Dibujar una serpiente en el tablero
    dibujarSerpiente(segmentoX, segmentoY, color) {
        this.contexto.fillStyle = color // Color del segmento
        this.contexto.fillRect(segmentoX, segmentoY, 15, 15) // Tamaño del segmento
    }

    // Dibujar una comida en el tablero
    dibujarComida(comidaX, comidaY, color) {
        this.contexto.beginPath();
        this.contexto.arc(comidaX, comidaY, 10, 0, 2 * Math.PI);
        this.contexto.fillStyle = color
        this.contexto.fill()
        this.contexto.stroke = 'black'
        this.contexto.closePath()
    }
}

module.exports = Tablero
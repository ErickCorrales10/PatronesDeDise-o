// Clase para dibujar la comida en el tablero
class DibujarComida {

    // Constructor que recibe el tablero como parámetro
    constructor(tablero) {
        this.tablero = tablero
    }
    
    // Método para dibujar la comida en el tablero
    dibujarComida(comida) {
        this.tablero.dibujarComida(comida.x, comida.y, comida.color) 
    }
}

module.exports = DibujarComida
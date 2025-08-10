// Importar los módulos necesarios para la clase
const ComponenteSerpiente = require ('../Composite/componente_serpiente.js')
const SegmentoSerpiente = require ('../Composite/segmento_serpiente.js')

// Clase para manejar a la serpiente (Composite)
class LogicaSerpiente extends ComponenteSerpiente {

    // Constructor para inicializar la serpiente
    constructor() {
        super() // Llama al constructor de la clase padre
        this.segmentos = [new SegmentoSerpiente(100, 100)] // Segmento inicial (array que contendrá a las hojas)
        this.direccion = 'Derecha'
    }

    // Método para mover a la serpiente
    mover() {
        const cabeza = { ...this.segmentos[0] } // Copia superficial del primer elemento del array
        
        // Mueve la cabeza a una nueva posición
        switch (this.direccion) {
            case "Arriba": cabeza.y -= 20; break
            case "Abajo": cabeza.y += 20; break
            case "Izquierda": cabeza.x -= 20; break
            case "Derecha": cabeza.x += 20; break
        }

        this.segmentos.unshift(new SegmentoSerpiente(cabeza.x, cabeza.y)) // Inserta la cabeza al inicio de la serpiente (array)
        this.segmentos.pop() // Elimina el último segemento para mantener el tamaño
    }

    // Método para crecer la serpiente
    crecer() {
        // Copia la posición de la cabeza actual para crear el nuevo segmento
        const nuevoSegmento = { ...this.segmentos[0] }
    
        // Mueve la cabeza a una nueva posición antes de agregar el nuevo segmento
        switch (this.direccion) {
            case "Arriba": nuevoSegmento.y -= 20; break
            case "Abajo": nuevoSegmento.y += 20; break
            case "Izquierda": nuevoSegmento.x -= 20; break
            case "Derecha": nuevoSegmento.x += 20; break
        }
    
        // Agrega el nuevo segmento al final de la serpiente
        this.segmentos.push(new SegmentoSerpiente(nuevoSegmento.x, nuevoSegmento.y))  
    }

    // Método para cambiar la dirección de la serpiente
    cambiarDireccion(nuevaDireccion) {
        // Objeto para evitar los giros opuestos
        const girosOpuestos = {
            Arriba: "Abajo",
            Abajo: "Arriba",
            Izquierda: "Derecha",
            Derecha: "Izquierda"
        }

        // Evitar cambio a la dirección opuesta
        if (girosOpuestos[this.direccion] !== nuevaDireccion)    
            this.direccion = nuevaDireccion
    }

    // Método para dibujar la serpiente
    dibujar(serpiente, tablero) {
        const segmento = new SegmentoSerpiente(0, 0)
        segmento.dibujar(serpiente, tablero) // Dibuja la serpiente
    }

    // Método para obtener la cabeza de la serpiente
    obtenerCabeza() {
        return this.segmentos[0] // Devuelve la cabeza actual
    }

    // Método para obtener el array con la serpiente
    obtenerSegmentos() {
        return this.segmentos
    }

    // Método para crear una nueva serpiente
    nuevaSerpiente() {
        this.segmentos = [new SegmentoSerpiente(100, 100)]
        this.direccion = 'Derecha'
    }
}

module.exports = LogicaSerpiente
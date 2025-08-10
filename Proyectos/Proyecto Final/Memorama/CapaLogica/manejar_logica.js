
// Clase para manejar la lógica del juego
class ManejarLogica {

    // Constructor de la clase 
    constructor(juego) {
        this.juego = juego
        this.seleccionadas = [] // Arreglo para almacenar la cartas seleccionadas
        this.parejasEncontradas = 0
    }

    // Método para manejar la lógica del click en las cartas
    manejarClick(carta, elementoCarta) {
        // Implementación del manejo del evento click en la carta
        if (this.seleccionadas.length >= 2)
            return

        this.seleccionadas.push({ carta, elementoCarta}) // Agregar un objeto con dos propiedades

        // Voltear la carta
        carta.voltear()
        elementoCarta.classList.remove('oculta')
        elementoCarta.style.backgroundImage = `url(${carta.image})`
        elementoCarta.classList.add('mostrada')

        // Verificar coincidencia si hay dos cartas seleccionadas
        if (this.seleccionadas.length == 2)
            setTimeout(() => 
                this.verificarCoincidencia()
            , 500) // Retraso para mostrar las cartas
    }

    // Método para verificar si se ha encontrada una pareja
    verificarCoincidencia() {
        // Desestructuración del array "seleccionadas" en variables
        const [
            { 
                carta: carta1, 
                elementoCarta: elemento1 
            }, 
            { 
                carta: carta2, 
                elementoCarta: elemento2 
            }
        ] = this.seleccionadas

        // Validar que las propiedades no sean undefined
        if (!carta1 || !elemento1 || !carta2 || !elemento2) {
            console.error('Error: Una o más cartas o elementos son inválidos:', this.seleccionadas);
            this.seleccionadas = []; // Limpiar las seleccionadas para evitar errores futuros
            return;
        } 

        // Comparar las imágenes de las cartas seleccionadas
        if (carta1.flyweight.image === carta2.flyweight.image) {
            //console.log('¡Pareja encontrada!')
            this.parejasEncontradas++
        } else {
            //console.log('No coinciden, se voltearán.')
            carta1.voltear()
            carta2.voltear()

            const cartasVolteadas = [elemento1, elemento2]
            
            // Ocultar las cartas nuevamente
            cartasVolteadas.forEach((elemento) => {
                elemento.style.backgroundImage = '' // Eliminar imagen
                elemento.classList.remove('mostrada')
                elemento.classList.add('oculta')
            })
        }

        //console.log(this.parejasEncontradas)

        // Verificar si se han encontrado todas las parejas
        if (this.parejasEncontradas === 12)
            this.juego.juegoGanado(this.objetoTablero)

        // Limpiar selección
        this.seleccionadas = []
    }
}

module.exports = ManejarLogica
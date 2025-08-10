// Importar el módulo para la comunicación con el proceso principal
const { ipcRenderer } = require('electron')

// Importar la clase Juego para manejar el juego del snake
const Juego = require('./CapaLogica/juego.js')

// Función para comenzar con el juego 
function comenzar() {

    // Obtener los elementos del DOM para interactuar con ellos
    const btnIniciar = document.getElementById('iniciar')
    const btnRegresar = document.getElementById('regresar')
    const btnSalir = document.getElementById('salir')

    const tablero = document.getElementById('tablero')
    const contenedorTiempo = document.getElementById('contenedor-tiempo')
    const reloj = document.getElementById('tiempo')
    const btnMenuBotones = document.getElementsByClassName('botones-menu')
    

    // Evento para iniciar el juego del memorama al presionar el botón "Iniciar"
    btnIniciar.addEventListener('click', () => {

        // Instanciar la clase Juego con los elementos del DOM
        const juego = new Juego(tablero, contenedorTiempo, reloj)

        // Mostrar y ocultar los componentes en la IU
        contenedorTiempo.style.display = 'flex'
        btnMenuBotones[0].style.right = '50px'
        btnIniciar.style.display = 'none'

        juego.iniciar() // Iniciar la lógica del juego
    })

    // Botón para volver al menú principal
    btnRegresar.addEventListener('click', () => {
        window.location.href = '../MenuPrincipal/menu.html'
    })

    // Botón para salir de la aplicación
    btnSalir.addEventListener('click', () => {
        ipcRenderer.send('cerrar-app')
    })
}

document.addEventListener('DOMContentLoaded', comenzar)
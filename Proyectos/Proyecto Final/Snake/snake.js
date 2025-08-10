// Importa el módulo para la comunicación con el proceso principal
const { ipcRenderer } = require('electron')

// Importa las clases necesarias para el juego y su lógica
const Juego = require('./CapaLogica/juego.js')
const EstadoJuego = require('./CapaDatos/estado_juego.js')
const Tablero = require('./CapaPresentacion/tablero.js')
const DibujarSerpiente = require('./CapaPresentacion/dibujarSerpiente.js')
const DibujarComida = require('./CapaPresentacion/dibujarComida.js')
const ControlEntrada = require('./CapaEntrada/Command/control_entrada.js')

// Función para comenzar el juego y establecer los listeners correspondientes
function comenzar() {

    // Campos para comenzar con el juego
    const btnIniciar = document.getElementById('iniciar')
    const btnParar = document.getElementById('parar')
    const canvas = document.getElementById('canvas')
    const contexto = canvas.getContext('2d')
    const puntaje = document.getElementById('puntaje')

    // Instancias de clases y objetos necesarios para el juego
    const estadoJuego = new EstadoJuego(canvas, puntaje)
    const tablero = new Tablero(canvas, contexto)
    const dibujarSerpiente = new DibujarSerpiente(tablero)
    const dibujarComida = new DibujarComida(tablero)
    const juego = new Juego(estadoJuego, tablero, dibujarSerpiente, dibujarComida)
    const controlEntrada = new ControlEntrada(juego)

    // Evento para el botón de iniciar el juego y establecer los listeners correspondientes
    btnIniciar.addEventListener('click', () => {

        btnIniciar.style.display = 'none'
        btnParar.style.display = 'block'

        juego.asignarControlEntrada(controlEntrada)
        juego.iniciar()
    })

    // Evento para el botón de parar el juego y establecer los listeners correspondientes
    btnParar.addEventListener('click', () => {
        btnIniciar.style.display = 'block'
        btnParar.style.display = 'none'
        
        juego.detener()
    })

    // Eventos para el botón de salir de la aplicación
    let btnSalir = document.getElementById('salir')

    btnSalir.addEventListener('click', () => {
        ipcRenderer.send('cerrar-app')
    })

    // Eventos para el botón de regresar
    let btnRegresar = document.getElementById('regresar')

    btnRegresar.addEventListener('click', () => {
        window.location.href = '../MenuPrincipal/menu.html'
    })

}


document.addEventListener('DOMContentLoaded', comenzar)
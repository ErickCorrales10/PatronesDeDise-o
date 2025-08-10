// Importación de modulos necesarios para el archivo
const EstadoJuego = require('../Modelo/singleton.js')
const JugadorHumano = require('../Controlador/Strategy/JugadorHumano.js')
const JugadorCpu = require('../Controlador/Strategy/JugadorCpu.js')
const DecoradorJuego = require('../Vista/Decorator/decoradorJuego.js')
const ControladorJuego = require('../Controlador/controlador_juego.js')
const ControladorJuegoCpu = require('../Controlador/controlador_juego_cpu.js')
const { ipcRenderer } = require("electron")

// Función para comezar con el juego
function comenzar() {
    // Campos de la clase
    let btnJugadorVsJugador = document.getElementById('jugador-vs-jugador')
    let btnJugadorVsCpu = document.getElementById('jugador-vs-maquina')
    let menu = document.getElementById('menu-juego')
    let tablero = document.getElementById('contenedor-tablero')

    // Evento para el juego uno contra uno
    btnJugadorVsJugador.addEventListener('click', () => {
        // Ocultar el menú y mostrar el tablero del juego
        menu.style.display = 'none'
        tablero.style.display = 'flex'

        // lógica del juego jugador vs jugador
        const estadoJuego = EstadoJuego.obtenerInstancia()
        const jugador1 = new JugadorHumano()
        const jugador2 = new JugadorHumano()
        const decorador = new DecoradorJuego(estadoJuego)
        const controlador = new ControladorJuego(estadoJuego, jugador1, jugador2, decorador)

        controlador.iniciar() // Iniciar la lógica del juego
    })

    // Evento para el juego uno contra la computadora
    btnJugadorVsCpu.addEventListener('click', () => {
        // Ocultar el menú y mostrar el tablero del juego
        menu.style.display = 'none'
        tablero.style.display = 'flex'

        // lógica del juego jugador vs cpu
        const estadoJuego = EstadoJuego.obtenerInstancia()
        const jugador = new JugadorHumano()
        const cpu = new JugadorCpu()
        const decorador = new DecoradorJuego(estadoJuego)
        const controlador = new ControladorJuegoCpu(estadoJuego, jugador, cpu, decorador)

        controlador.iniciar() // Iniciar la lógica del juego
    })

    // Eventos para los botones de salir de la aplicación
    let btnSalir = document.getElementById('salir')
    let btnSalir2 = document.getElementById('salir2')

    btnSalir.addEventListener('click', () => {
        ipcRenderer.send('cerrar-app')
    })

    btnSalir2.addEventListener('click', () => {
        ipcRenderer.send('cerrar-app')
    })

    // Eventos para los botones de regresar
    let btnRegresar = document.getElementById('regresar')
    let btnRegresar2 = document.getElementById('regresar2')

    btnRegresar.addEventListener('click', () => {
        window.location.href = '../../MenuPrincipal/menu.html'
    })

    btnRegresar2.addEventListener('click', () => {
        // Regresar al menú principal del Tic Tac Toe
        window.location.href = '../Vista/tic_tac_toe.html'
    })
}

document.addEventListener('DOMContentLoaded', comenzar)
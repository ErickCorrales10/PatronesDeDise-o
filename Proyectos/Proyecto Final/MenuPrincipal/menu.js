
// Importar el módulo para interactuar con el proceso principal
const { ipcRenderer } = require('electron')

// Función para comenzar con el juego, esta función se ejecuta al cargar la página
function comenzar() {

    // Obtener los botones y componentes del menú principal
    let btnSalir = document.getElementById('btn-salir')
    let cerrarSesion = document.getElementById('cerrar-sesion')
    let btnMenu = document.getElementById('btn-menu')
    let menuOpciones = document.getElementById('menu-opciones')
    let nombreUsuario = document.getElementById('nombre-usuario')
    let idUsuario

    // Mostrar el nombre del usuario en la parte superior
    ipcRenderer.send('nombre-usuario')
    ipcRenderer.on('nombre-usuario-enviado', (event, usuario, id) => {
        console.log('Nombre del usuario:', usuario)
        idUsuario = id  // Almacenar el ID del usuario para usarlo en otros eventos
        nombreUsuario.textContent = `Bienvenido, ${usuario}`
    })

    // Mostrar y ocultar el menú de opciones
    btnMenu.addEventListener('click', () => {
        if (menuOpciones.style.display === 'none') 
            menuOpciones.style.display = 'block'
        else
            menuOpciones.style.display = 'none'
    })

    // Cerrar Sesión
    cerrarSesion.addEventListener('click', () => {
        window.location.href = '../Login/login.html' // Redirigir al login
    })
    
    // Cerrar la aplicación al hacer click en el botón de salir
    btnSalir.addEventListener('click', () => {
        ipcRenderer.send('cerrar-app')
    })

    /************* Funcionalidad de los botones de los minijuegos ****************/

    /*******************************************************************************/
    /**************** Abrir el minijuego de Tic Tac Toe ****************************/
    /*******************************************************************************/
    let btnTicTacToe = document.getElementById('btn-tictactoe')
    
    btnTicTacToe.addEventListener('click', (event) => {
        event.preventDefault() // Evitar recargar la pógina

        ipcRenderer.send('abrir-tic-tac-toe')
    })  

    ipcRenderer.on('tic-tac-toe', () => {
        // Redirigir al TicTacToe
        window.location.href = '../TicTacToe/Vista/tic_tac_toe.html'
    })

    /*******************************************************************************/
    /*********************  Abrir el minijuego de Snake ****************************/
    /*******************************************************************************/

    let btnSnake = document.getElementById('btn-snake')
    
    btnSnake.addEventListener('click', (event) => {
        event.preventDefault() // Evitar recargar la pógina

        ipcRenderer.send('abrir-snake')
    })

    ipcRenderer.on('snake', () => {
        // Redirigir al Snake
        window.location.href = '../Snake/snake.html'
    })

    /*******************************************************************************/
    /*********************  Abrir el minijuego de Memorama *************************/
    /*******************************************************************************/
    let btnMemorama = document.getElementById('btn-memorama')

    btnMemorama.addEventListener('click', (event) => {
        event.preventDefault() // Evitar recargar

        ipcRenderer.send('abrir-memorama')
    })

    ipcRenderer.on('memorama', () => {
        // Redirigir al Memorama
        window.location.href = '../Memorama/memorama.html'
    })



}

document.addEventListener('DOMContentLoaded', comenzar, false)
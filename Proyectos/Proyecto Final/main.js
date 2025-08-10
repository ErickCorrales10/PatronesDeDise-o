// Importar módulos de electron, app (ciclo de vida de la aplicación),
// BrowserWindow (clase para crear y gestionar ventanas en la app),
// ipcMain (módulo para manejar la comunicación entre el proceso principal y los procesos de renderizado)
const { app, BrowserWindow, ipcMain } = require("electron")
const mysql = require('mysql2')

// Variables globales para almacenar las ventanas
let ventanaLogin
let ventanaRegistro

// Variables globales para almacenar los datos del usuario logueado
let nombreUsuario
let id_usuario

// Crar la conexión a la base de datos
const conexion = mysql.createConnection({
    host: 'localhost',
    user: 'root',
    password: '',
    database: 'minijuegos'
})

// Conectarse a la base de datos
conexion.connect((err) => {
    if (err)
        console.error('Error conectando la base de datos:', err)
    else
        console.log('Base de datos conectada correctamente')
})

// Crear ventana de l inicio de sesión
function crearVentanaLogin() {
    // Crear una ventana de navegador
    ventanaLogin = new BrowserWindow({
        width: 800,
        height: 600,
        resizable: false,
        webPreferences: {
            nodeIntegration: true,
            contextIsolation: false
        }
    })

    // Cargar la página principal en la ventana
    ventanaLogin.loadFile("Login/login.html")

    // Abrir las herramientas de desarrollo (opcional)
    // ventanaLogin.webContents.openDevTools()

    // Cuando la ventana se cierre
    ventanaLogin.on("closed", () => {
        ventanaLogin = null
    })

    // Escuchar el evento para iniciar sesión
    ipcMain.on('login', (event, { usuario, contrasena}) => {
        
        // Consultar si el usuario existe en la base de datos
        const consulta = 'SELECT * FROM usuarios WHERE nombre_usuario = ? AND contrasena = ?'
        conexion.query(consulta, [usuario, contrasena], (err, resultados) => {
            if (err) {
                console.error('Error consultando la base de datos:', err)
                event.reply('error-login', 'Error consultando la base de datos')
                return
            }

            if (resultados.length > 0) 
            {
                // El usuario existe en la base de datos
                event.reply('login-exitoso')
                nombreUsuario = usuario
                id_usuario = resultados[0].id
            }
            else
                // Datos incorrectos en la base de datos
                event.reply('login-fallido', 'El usuario o contraseña son incorrectos')
        })
    })

    // Manejar el evento para mostrar un mensaje cuando los campos están vacíos
    ipcMain.on('campos-vacios', (event) => {
        event.reply('campos-sin-datos')
    })
}

// Escuchar el evento para regresar el nombre del usuario logueado
ipcMain.on('nombre-usuario', (event) => {
    event.reply('nombre-usuario-enviado', nombreUsuario, id_usuario)
})

// Escuchar el evento para cerrar la aplicación
ipcMain.on('cerrar-app', () => {
    app.quit()
})

// Escuchar el evento para abrir la página de registro
ipcMain.on('abrir-registro', () => {
    crearVentanaRegistroUsuario()
})

// Crear la ventana de registro de usuario
function crearVentanaRegistroUsuario() {
    ventanaRegistro = new BrowserWindow({
        width: 700,
        height: 500,
        resizable: false,
        webPreferences: {
            nodeIntegration: true,
            contextIsolation: false
        }
    })

    // Cargar el archivo HTML correspondiente
    ventanaRegistro.loadFile("Login/registro_usuario.html")

    // Cuando se cierre la ventana de registro, se limpia la referencia
    ventanaRegistro.on("closed", () => {
        ventanaRegistro = null
    })

    // Abrir las herramientas de desarrollo (opcional)
    // ventanaLogin.webContents.openDevTools()

    // Cerrar la ventana de registro
    ipcMain.on('cerrar-registro', () => {
        if (ventanaRegistro)
            ventanaRegistro.close()
    })

    // Lógica de registro
    ipcMain.on('registrar', (event, { usuario, contrasena }) => {

        // Verificar si el usuario ya existe
        const consultaVerificar = 'SELECT *FROM usuarios WHERE nombre_usuario = ?'
        conexion.query(consultaVerificar, [usuario], (err, resultados) => {
            if (err) {
                console.error('Error consultando la base de datos', err)
                event.reply('error-registro', 'Error consultando la base de datos')
                return
            }

            if (resultados.length > 0) 
                event.reply('error-registro', 'El usuario ya existe')
            else {
                // Registrar el nuevo usuario
                const consultaInsertar = 'INSERT INTO usuarios (nombre_usuario, contrasena) VALUES (?, ?)'
                conexion.query(consultaInsertar, [usuario, contrasena], (err, resultados) => {
                    if (err)
                    {
                        console.error('Error registrando en la base de datos:', err)
                        event.reply('error-registro', 'Error registrando en la base de datos')
                        return
                    }

                    event.reply('registro-exitoso')
                })
            }
        })
    })
}

/***********************************************************************************************/
/*************************************  Ventanas de los minijuegos *****************************/
/***********************************************************************************************/

// Abrir la ventana del Tic Tac Toe
ipcMain.on('abrir-tic-tac-toe', (event) => {
    event.reply('tic-tac-toe') 
})

// Abrir la ventana del Snake
ipcMain.on('abrir-snake', (event) => {
    event.reply('snake')
})

// Abrir la ventana del Memorama
ipcMain.on('abrir-memorama', (event) => {
    event.reply('memorama')    
})

/***********************************************************************************************/
/***********************************************************************************************/
/***********************************************************************************************/

// Ejecutar la creación de la ventana cuando Electron termine de inicializarse
app.whenReady().then(crearVentanaLogin);

// Cuando la ventana principal se cierre, cerrar todas las demás ventanas
app.on('window-all-closed', () => {
    if (process.platform !== 'darwin')
        app.quit();
})

// Cuando todas las ventanas hayan sido cerradas, salir de la aplicación
app.on('activate', () => {
    if (BrowserWindow.getAllWindows().length === 0)
        crearVentanaLogin();
})


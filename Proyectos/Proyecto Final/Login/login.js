// Importar el módulo ipcRender del paquete Electron
const { ipcRenderer } = require("electron")

// Evento para iniciar con la funcionalidad del login al cargar la página
document.addEventListener("DOMContentLoaded", () => {
    
    // Obtener los botones de login y registro
    const btnLogin = document.getElementById("btn-login")
    const btnRegistrar = document.getElementById('btn-registrar')

    // Manejador para el formulario de login
    btnLogin.addEventListener("click", (event) => {   
        event.preventDefault(); // Evitar recargar la página

        // Validar las credenciales con la base de datos
        const usuario = document.getElementById("usuario").value
        const contrasena = document.getElementById("contrasena").value

        // Validar que los campos no estén vacíos
        if ((usuario != "" && usuario != null) && (contrasena != "" && contrasena != null))
            // Luego de validar, enviar la información al proceso principal
            ipcRenderer.send("login", { usuario, contrasena })

        else
            ipcRenderer.send('campos-vacios') // En caso de que los campos esten vacíos
    });

    // Manejador para el botón de registro
    btnRegistrar.addEventListener("click", () => {
        // Enviar mensaje al proceso principal para abrir el formulario de registro
        ipcRenderer.send('abrir-registro')
    })

    // Manejador para cuando el login es exitoso
    ipcRenderer.on("login-exitoso", () => {
        // Redirigir al menú principal
        window.location.href = "../MenuPrincipal/menu.html";
    });
    
    // Manejador para cuando el login falla
    ipcRenderer.on("login-fallido", (event, message) => {
        alert(message);  // Mostrar mensaje de error
        const usuario = document.getElementById('usuario')
        const contrasena = document.getElementById('contrasena')

        // Limpiar los campos de usuario y contraseña en caso de que falló el login
        usuario.value = ''
        contrasena.value = ''
    })

    // Manejador para cuando se intenta ingresar sin datos en los campos de usuario y contraseña
    ipcRenderer.on('campos-sin-datos', () => {
        alert('Por favor, llene los campos de usuario y contraseña')
    })
})

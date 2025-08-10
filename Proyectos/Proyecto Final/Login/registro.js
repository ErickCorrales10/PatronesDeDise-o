// Importar el módulo ipcRenderer del paquee electron para la comunicación asíncrona entre el proceso
// de renderizado y el proceso principal
const { ipcRenderer } = require("electron")

// Manejar el evento cuando se cargo la ventana de registro
document.addEventListener("DOMContentLoaded", () => {
    
    // Obtener los botones de la ventana
    const btnRegistrar = document.getElementById('btn-registro')

    // Manejador para el formulario de registro
    btnRegistrar.addEventListener("click", (event) => {   
        event.preventDefault(); // Evitar recargar la página

        // Validar las credenciales con la base de datos
        const usuario = document.getElementById("usuario").value
        const contrasena = document.getElementById("contrasena").value

        // Si las credenciales son válidas, enviarlos al proceso principal para registrar el nuevo usuario
        if ((usuario != "" && usuario != null) && (contrasena != "" && contrasena != null))
            // Enviar los datos al proceso principal para registrar el nuevo usuario
            ipcRenderer.send("registrar", { usuario, contrasena })
        else
            alert("Por favor, complete los campos de usuario y contraseña.")
    })

    // Manejador para el registro exitoso
    ipcRenderer.on("registro-exitoso", () => {
        alert("Registro exitoso!")
        ipcRenderer.send('cerrar-registro')
    });

    // Manejador para un error en el registro
    ipcRenderer.on("error-registro", (event, message) => {
        alert(message) // Mostrar el mensaje de error
    });
})

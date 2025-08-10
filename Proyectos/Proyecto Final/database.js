const mysql  = require('mysql2')

// Configura la conexión
const conexion = mysql.createConnection({
    host: 'localhost',
    user: 'root',
    password: '',
    database: 'minijuegos'
})

// Conectar a la base de datos
conexion.connect((err) => {
    if (err) {
        console.error("Error conectando a la base de datos:", err)
        return
    }

    console.log("Conexión exitosa a la base de datos con Mysql")
})

module.exports = conexion
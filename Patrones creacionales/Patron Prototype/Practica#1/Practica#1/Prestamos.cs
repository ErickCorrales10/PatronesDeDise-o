using System;

namespace PatronPrototipoArticulo
{
    class Prestamos : Usuario
    {
        // Campos de la clase
        private static int _contadorPrestamos = 0;

        private  int _idPrestamo;
        private Articulo _articuloPrestado;
        private Usuario _usuarioPrestamo;
        private DateTime _fechaPrestamo;
        private DateTime _fechaDevolucion;


        // Propiedades de la clase
        public int IdPrestamo { get => _idPrestamo; set => _idPrestamo = value; }
        public Articulo ArticuloPrestado { get => _articuloPrestado; set => _articuloPrestado = value; }
        public Usuario UsuarioPrestamo { get => _usuarioPrestamo; set => _usuarioPrestamo = value; }
        public DateTime FechaPrestamo { get => _fechaPrestamo; set => _fechaPrestamo = value; }
        public DateTime FechaDevolucion { get => _fechaDevolucion; set => _fechaDevolucion = value; }
        

        // Constructor de la clase
        public Prestamos(Usuario usuario, Articulo articulo)
        {
            _usuarioPrestamo = usuario;
            _articuloPrestado = articulo;
            _fechaPrestamo = DateTime.Now;
            _fechaDevolucion = _fechaPrestamo.AddDays(7); // Prestamo por 7 días
            _idPrestamo = ++_contadorPrestamos; // Incrementa el ID de préstamo en 1 cada vez que se crea un nuevo préstamo
        }

        // Métodos de la clase
        public string VerInformacion()
        {
            return $"\tPréstamo ID: {_idPrestamo}\n\tArtículo: {_articuloPrestado.NombreArticulo}\n\tUsuario: {_usuarioPrestamo.Matricula}\n" +
                $"\tFecha de préstamo: {_fechaPrestamo.ToShortDateString()}\n\tFecha de devolución: {_fechaDevolucion.ToShortDateString()}\n";
        
        }

        public bool DevolucionVencida() => DateTime.Now > _fechaDevolucion;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace PatronPrototipoArticulo
{
    class Usuario
    {
        // Campos de la clase
        private string _matricula = "";
        private List<Prestamos> _listaPrestamos = new List<Prestamos>();


        // Propiedades de la clase
        public List<Prestamos> Prestamos { get => _listaPrestamos; set => _listaPrestamos = value; }
        public string Matricula { set => _matricula = value; get => _matricula; }

        // Métodos de la clase
        public void IngresarMatricula() 
        {
            Console.WriteLine("\n\n\t\t\tSistema de gestión de la biblioteca\n\n");
            Console.Write("\t\tIngrese su matrícula: ");
            _matricula = Console.ReadLine() ?? "Null";
        }

        public void AgregarPrestamo(Usuario usuario, Articulo articulo)
        {
            if (articulo.NumeroCopias > 0)
            {
                Prestamos nuevoPrestamo = new Prestamos(usuario, articulo);
                _listaPrestamos.Add(nuevoPrestamo);
                articulo.NumeroCopias--;
                Console.WriteLine($"\n\n\t\tEl artículo {articulo.NombreArticulo} ha sido prestado a {usuario.Matricula}\n\t\tCopias restantes: {articulo.NumeroCopias}\n");
            }
            else
                Console.WriteLine("\n\n\t\tNo hay copias disponibles para prestar");

            Console.ReadKey();
        }

        public void EliminarPrestamo(Usuario usuario)
        {
            Articulo articulo = SeleccionarArticuloPrestado(usuario);
            Prestamos ?prestamoEliminar = _listaPrestamos
                .FirstOrDefault(p => p.UsuarioPrestamo.Matricula == 
                usuario.Matricula && p.ArticuloPrestado.IdArticulo == 
                articulo.IdArticulo);

            if(prestamoEliminar != null)
            {
                _listaPrestamos.Remove(prestamoEliminar);
                articulo.NumeroCopias++;
                Console.WriteLine($"\n\n\tEl artículo {articulo.NombreArticulo} ha sido devuelto\n\tCopias disponibles: {articulo.NumeroCopias}");
            }
            else
                Console.WriteLine("\n\n\tNo se encontró el préstamo para devolver");

            Console.ReadKey();
        }

        public bool ValidarUsuario()
        {
            // Validar Usuario
            if(Matricula.Length > 4)
            {
                Console.WriteLine($"\n\t\t\tBienvenido alumno con la matrícula: {Matricula}");
                Console.ReadKey();
                return true;
            }
            else if(Matricula.Length == 4)
            {
                Console.WriteLine($"\n\t\t\tBienvenido profesor con la matrícula: {Matricula}");
                Console.ReadKey();
                return true;
            }
            else
            {
                Console.WriteLine($"\n\t\t\tMatrícula inválida: {Matricula}");
                Console.ReadKey();
                return false;
            }
        }

        public void VerPrestamos()
        {
            Console.WriteLine("\n\t\t\tPréstamos activos:\n");
            foreach(var prestamo in Prestamos)
                Console.WriteLine(prestamo.VerInformacion());
        }

        public Articulo SeleccionarArticuloPrestado(Usuario usuario)
        {
            Console.WriteLine($"\n\t\t\tArtículos prestados a {usuario.Matricula}:\n");
            for (int i = 0; i < _listaPrestamos.Count; i++)
                Console.WriteLine($"\t{i + 1}) {_listaPrestamos[i].ArticuloPrestado.NombreArticulo}");

            Console.Write("\n\t\tSeleccione el número de artículo: ");
            int opcion = Convert.ToInt32(Console.ReadLine());

            return _listaPrestamos[opcion - 1].ArticuloPrestado;
        }
    }
}
using System;
using System.Collections.Generic;

namespace PiscinaDeObjetos
{
    // // Ejemplo de uso del patrón piscina de objetos
    public class Program
    {
        public static void Main(string[] args) 
        {
            var pool = new PoolDeConexiones(2); // Piscina con un máximo de 2 conexiones

            // Obtener conexiones
            try{
                var conexion1 = pool.ObtenerConexion();
                Console.WriteLine(conexion1.Conectar());

                var conexion2 = pool.ObtenerConexion();
                Console.WriteLine(conexion2.Conectar());

                // Liberar conexiones
                pool.LiberarConexion(conexion1);
                pool.LiberarConexion(conexion2);
                
            } catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
            
            try
            {
                // Intentar obtener una conexión de nuevo
                var conexion3 = pool.ObtenerConexion();
                Console.WriteLine(conexion3.Conectar());

                // Liberar la última conexión
                pool.LiberarConexion(conexion3);

            } catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }

        }
    }

    // Clase que representa un objeto que será administrado por la piscina
    class Conexion
    {
        public string Conectar() => "Conexión establecida.";

        public string Desconectar() => "Conexión cerrada.";
    }

    // ? Clase que reresenta la piscina de objetos
    class PoolDeConexiones
    {
        private readonly List<Conexion> _disponibles;
        private readonly List<Conexion> _ocupadas;
        private readonly int _maximo;

        public PoolDeConexiones(int maximo)
        {
            _maximo = maximo;
            _disponibles = new List<Conexion>();
            _ocupadas = new List<Conexion>();
        }

        public Conexion ObtenerConexion()
        {
            if(_disponibles.Count > 0)
            {
                var conexion = _disponibles[0];
                _disponibles.RemoveAt(0);
                _ocupadas.Add(conexion);
                return conexion;
            }

            else if(_ocupadas.Count < _maximo)
            {
                var nuevaConexion = new Conexion();
                _ocupadas.Add(nuevaConexion);
                return nuevaConexion;
            }

            throw new Exception("No hay conexiones disponibles.");
        }

        public void LiberarConexion(Conexion conexion)
        {
            if(_ocupadas.Remove(conexion))
                _disponibles.Add(conexion);
            else
                throw new Exception("La conexión no pertenece a la piscina.");
        }
    }
}


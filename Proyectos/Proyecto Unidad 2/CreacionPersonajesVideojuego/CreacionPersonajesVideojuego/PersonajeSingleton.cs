using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego
{
    // Clase que implementa el patrón Singleton para gestionar la creación de personajes.
    public class PersonajeSingleton
    {
        // Variable estática privada para almacenar la única instancia de la clase.
        private static PersonajeSingleton _instance;

        private static readonly object _lock = new object(); // Objeto de bloqueo para controlar el acceso concurrente a la instancia.

        // Lista para almacenar los personajes creados.
        private List<CrearPersonaje> _personajes;

        // Listas para almacenar diferentes tipos de raza.
        private List<TipoRaza> _humano;
        private List<TipoRaza> _mutante;
        private List<TipoRaza> _demonio;
        private List<TipoRaza> _cyborg;
        private List<TipoRaza> _elfo;
        private List<TipoRaza> _triton;
        private List<TipoRaza> _angel;
        private List<TipoRaza> _alienigena;
        private List<TipoRaza> _vampiro;

        // Constructor privado para evitar instanciación externa
        private PersonajeSingleton()
        {
            // Inicializa las listas para almacenar personajes y tipos de raza.
            _personajes = new List<CrearPersonaje>();
            _humano = new List<TipoRaza>();
            _alienigena = new List<TipoRaza>();
            _angel = new List<TipoRaza>();
            _cyborg = new List<TipoRaza>();
            _demonio = new List<TipoRaza>();
            _elfo = new List<TipoRaza>();
            _mutante = new List<TipoRaza>();
            _triton = new List<TipoRaza>();
            _vampiro = new List<TipoRaza>();
        }

        // Propiedad estática que proporciona acceso global a la instancia de la clase.
        public static PersonajeSingleton Instance
        {
            get
            {
                lock (_lock) // Bloquea el acceso para evitar problemas de concurrencia.
                {
                    // Si la instancia no ha sido creada, la crea.
                    if (_instance == null)
                    {
                        _instance = new PersonajeSingleton();
                    }
                    return _instance; // Retorna la única instancia.

                }
            }
        }

        // Método para agregar un personaje y su tipo de raza al almacenamiento.
        public void AgregarPersonaje(CrearPersonaje personaje, TipoRaza tipoPersonaje, string raza)
        {
            _personajes.Add(personaje); // Agrega el personaje a la lista de personajes.

            // Agrega el tipo de raza a la lista correspondiente según la raza proporcionada.
            if (raza == "Humano")
                _humano.Add(tipoPersonaje);
            else if (raza == "Vampiro")
                _vampiro.Add(tipoPersonaje);
            else if (raza == "Mutante")
                _mutante.Add(tipoPersonaje);
            else if (raza == "Alienígena")
                _alienigena.Add(tipoPersonaje);
            else if (raza == "Angel")
                _angel.Add(tipoPersonaje);
            else if (raza == "Demonio")
                _demonio.Add(tipoPersonaje);
            else if (raza == "Tritón")
                _triton.Add(tipoPersonaje);
            else if (raza == "Elfo")
                _elfo.Add(tipoPersonaje);
            else if (raza == "Cyborg")
                _cyborg.Add(tipoPersonaje);
            else
                throw new ArgumentException("Personaje sin Raza");
        }

        // Método para obtener la lista de personajes creados.
        public List<CrearPersonaje> ObtenerPersonajes()
        {
            return _personajes;
        }

        // Método para obtener la lista de tipos de raza según la raza proporcionada.
        public List<TipoRaza> ObtenerTipoRaza(string raza)
        {
            // Devuelve la lista de tipos de raza correspondiente a la raza solicitada.
            if (raza == "Humano")
                return _humano;
            else if (raza == "Vampiro")
                return _vampiro;
            else if (raza == "Mutante")
                return _mutante;
            else if (raza == "Alienígena")
                return _alienigena;
            else if (raza == "Angel")
                return _angel;
            else if (raza == "Demonio")
                return _demonio;
            else if (raza == "Tritón")
                return _triton;
            else if (raza == "Elfo")
                return _elfo;
            else
                return _cyborg;

        }
    }
}

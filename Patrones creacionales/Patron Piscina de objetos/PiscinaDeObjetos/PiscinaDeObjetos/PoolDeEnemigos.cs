using PiscinaDeObjetos;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiscinaDeObjetos
{
    // La clase PoolDeEnemigos implementa el patrón Piscina de Objetos.
    // Este patrón permite reutilizar instancias de objetos en lugar de crear nuevas constantemente,
    // optimizando el rendimiento.
    public class PoolDeEnemigos
    {

        // Listas que gestionan los enemigos disponibles y los enemigos en uso.
        // _disponibles: enemigos que están listos para ser reutilizados.
        // _ocupados: enemigos que están actualmente en uso en el juego.
        private readonly List<Enemigo> _disponibles;
        private readonly List<Enemigo> _ocupados;
        private readonly int _maximo; // Cantidad máxima de enemigos que puede haber en la piscina.

        // Constructor que inicializa la piscina con una cantidad máxima de enemigos.
        public PoolDeEnemigos(int maximo)
        {
            _maximo = maximo;
            _disponibles = new List<Enemigo>(); // Lista de enemigos disponibles para reutilizar.
            _ocupados = new List<Enemigo>(); // Lista de enemigos que están siendo utilizados.


            // Inicializa la piscina con el número máximo de enemigos.
            // Se crean enemigos por adelantado para que estén listos cuando se necesiten.
            for (int i = 0; i < _maximo; i++)
            {
                var enemigo = new Enemigo(this);
                _disponibles.Add(enemigo);
            }
        }

        // Método para obtener un enemigo de la piscina.
        // Si hay enemigos disponibles en la lista, se reutiliza uno.
        public Enemigo ObtenerEnemigo()
        {
            if (_disponibles.Count > 0)
            {
                var enemigo = _disponibles.First(); // Toma el primer enemigo disponible.
                _disponibles.RemoveAt(0); // Elimina el enemigo de la lista de disponibles.
                _ocupados.Add(enemigo); // Agrega el enemigo a la lista de ocupados (en uso).
                return enemigo; // Devuelve el enemigo listo para usar.
            }
            else
            { 
                throw new Exception("No hay enemigos disponibles");
            }
        }

        // Método para liberar un enemigo y devolverlo a la piscina de disponibles.
        public void LiberarEnemigos(Enemigo enemigo)
        {
            _ocupados.Remove(enemigo);
            _disponibles.Add(enemigo);
        }

        // Método para obtener una lista de los enemigos actualmente en uso (ocupados).
        public List<Enemigo> GetEnemigosCreados() => _ocupados;
    }
}
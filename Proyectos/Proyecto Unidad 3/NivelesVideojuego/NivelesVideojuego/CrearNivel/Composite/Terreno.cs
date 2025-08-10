using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NivelesVideojuego.CrearNivel
{
    public class Terreno : IElementoMapa
    {
        public string Nombre { get; set; }
        private List<IElementoMapa> _elementos = new List<IElementoMapa>();

        public Terreno(string nombre) => Nombre = nombre;

        public void AgregarElemento(IElementoMapa elemento) => _elementos.Add(elemento);

        public void EliminarElementos(IElementoMapa elemento) => _elementos.Remove(elemento);

        public void EnviarAlFondo(IElementoMapa elemento)
        {
            if (_elementos.Contains(elemento))
            {
                _elementos.Remove(elemento);
                _elementos.Insert(0, elemento);
            }
        }

        public void EnviarAlFrente(IElementoMapa elemento)
        {
            if (_elementos.Contains(elemento))
            {
                _elementos.Remove(elemento);
                _elementos.Add(elemento);
            }
        }

        public void Dibujar(Graphics g)
        {
            Console.WriteLine($"Dibujando Terreno: {Nombre}");
            foreach (var elemento in _elementos)
                elemento.Dibujar(g);
        }

        public void MostrarDetalles()
        {
            Console.WriteLine($"{Nombre} contiene los siguientes elementos:");
            foreach (var elemento in _elementos)
            {
                Console.Write("\t"); // Indenta la salida para los elementos hijos
                elemento.MostrarDetalles(); // Llama al método MostrarDetalles de cada elemento
            }
        }
    }
}

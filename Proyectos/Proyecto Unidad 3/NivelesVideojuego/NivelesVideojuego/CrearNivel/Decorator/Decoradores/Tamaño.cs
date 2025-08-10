using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NivelesVideojuego
{
    public class Tamaño : ElementoDecorador
    {
        private int _nuevoAncho;
        private int _nuevoAlto;
        private Point _location;

        public Tamaño(IElementoMapa elemento, int ancho, int alto, Point location) : base(elemento)
        {
            _nuevoAncho = ancho;
            _nuevoAlto = alto;
            _location = location;
        }

        public override void Dibujar(Graphics g)
        {
            // Cambia el tamaño antes de dibujar
            // Dibujar el objeto con el nuevo tamaño
            // Aquí simplemente cambiamos el tamaño antes de dibujar
            Rectangle newRect = new Rectangle(_location.X, _location.Y, _nuevoAncho, _nuevoAlto);
            g.DrawImage(((ObjetoMapa)_elemento).Imagen, newRect); 
        }
    }
}

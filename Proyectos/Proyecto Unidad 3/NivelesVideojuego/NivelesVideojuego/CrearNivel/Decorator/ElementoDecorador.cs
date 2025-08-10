using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NivelesVideojuego
{
    public abstract class ElementoDecorador : IElementoMapa
    {
        protected IElementoMapa _elemento;

        public ElementoDecorador(IElementoMapa elemento) => _elemento = elemento;

        public virtual void Dibujar(Graphics g)
        {
            _elemento.Dibujar(g);
        }

        public void MostrarDetalles()
        {

        }
        
    }
}

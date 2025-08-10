using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NivelesVideojuego
{
    public class ObjetoMapa : IElementoMapa
    {
        public Image Imagen { get; }
        public Rectangle Rect { get; }

        public ObjetoMapa(Image imagen, Rectangle rect)
        {
            Imagen = imagen;
            Rect = rect;
        }

        public void Dibujar(Graphics g)
        {
            g.DrawImage(Imagen, Rect);
        }

        public void MostrarDetalles()
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NivelesVideojuego
{
    public interface IElementoMapa
    {
        //void Dibujar(Panel panel);
        void Dibujar(Graphics g);
        void MostrarDetalles();
    }
}

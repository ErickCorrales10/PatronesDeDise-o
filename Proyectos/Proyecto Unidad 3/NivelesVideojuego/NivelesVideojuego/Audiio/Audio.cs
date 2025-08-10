using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace NivelesVideojuego
{
    public static class Audio
    {
        public static WindowsMediaPlayer wPlayer = new WindowsMediaPlayer();
        static string rutaTemporal;
        static int ban = 0;


        static Audio()
        {
            wPlayer.settings.setMode("loop", true);
            wPlayer.settings.volume = 50;
        }

        public static void ModificarVolumen(int valor)
        {
            wPlayer.settings.volume = valor;
        }

        public static void Play()
        {
            rutaTemporal = Path.Combine(Path.GetTempPath(), "fondomusica.mp3");

            // Establece la ruta del archivo de sonido
            try
            {
                if (ban == 0)
                { 
                    File.WriteAllBytes(rutaTemporal, Properties.Resources.fondo1);
                    wPlayer.URL = rutaTemporal;
                    ban = 1;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("EL archivo de música no se encuentra en la ruta");
            }

            wPlayer.controls.play();
        }
    }
}

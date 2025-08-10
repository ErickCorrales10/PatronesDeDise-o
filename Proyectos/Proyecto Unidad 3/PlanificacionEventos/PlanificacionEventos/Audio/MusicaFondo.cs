using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace PlanificacionEventos
{
    // Clase estática para manejar la música de fondo en la aplicación
    public static class MusicaFondo
    {
        // Instancia del reproductor de Windows Media Player para controlar la música de fondo
        public static WindowsMediaPlayer wPlayer = new WindowsMediaPlayer();

        // Ruta temporal para almacenar el archivo de música de fondo
        static string rutaTemporal;

        // Bandera para controlar si el archivo de música ya se cargó (0: no cargado, 1: cargado)
        static int ban = 0;

        // Constructor estático que configura el reproductor para reproducir en bucle y ajustar el volumen inicial
        static MusicaFondo()
        {
            wPlayer.settings.setMode("loop", true);  // Configura el reproductor en modo bucle
            wPlayer.settings.volume = 50;            // Establece el volumen inicial
        }

        // Método para ajustar el volumen del reproductor
        public static void ModificarVolumen(int value) => wPlayer.settings.volume = value;

        // Método para iniciar la reproducción de la música de fondo
        public static void Play()
        {
            // Ruta temporal para almacenar el archivo de música
            rutaTemporal = Path.Combine(Path.GetTempPath(), "fondomusica.mp3");

            try
            {
                // Verifica si el archivo de música ya fue cargado en la ruta temporal
                if (ban == 0)
                {
                    // Escribe el archivo de música en la ruta temporal desde los recursos del proyecto
                    File.WriteAllBytes(rutaTemporal, Properties.Resources.musicaFondo);

                    // Establece la URL del archivo de música para el reproductor y marca el archivo como cargado
                    wPlayer.URL = rutaTemporal;
                    ban = 1;
                }
            }
            catch (Exception)
            {
                // Muestra un mensaje de error si el archivo de música no se encuentra
                MessageBox.Show("El archivo de música no se encuentra en la ruta");
            }

            // Inicia la reproducción de la música
            wPlayer.controls.play();
        }
    }
}

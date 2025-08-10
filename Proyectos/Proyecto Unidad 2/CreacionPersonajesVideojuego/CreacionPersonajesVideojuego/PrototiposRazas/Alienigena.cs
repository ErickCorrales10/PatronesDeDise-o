using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.PrototiposRazas
{
    public class Alienigena : TipoRaza
    {
        public override TipoRaza Clone()
        {
            return (Alienigena)this.MemberwiseClone();
            // Devuelve una copia superficial del objeto
        }

        public override string VerInformacion()
        {
            return $"Nombre de la raza: {NombreTipoRaza}\nNombre del pesonaje: " +
             $"{NombrePersonaje}";
        }
    }
}

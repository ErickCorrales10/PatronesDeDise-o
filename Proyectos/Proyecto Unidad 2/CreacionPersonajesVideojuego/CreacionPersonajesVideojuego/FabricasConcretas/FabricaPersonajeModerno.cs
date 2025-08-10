using CreacionPersonajesVideojuego.ProductosAbstractos;
using CreacionPersonajesVideojuego.ProductosConcretos.Armaduras;
using CreacionPersonajesVideojuego.ProductosConcretos.Armas;
using CreacionPersonajesVideojuego.ProductosConcretos.Habilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego.FabricasConcretas
{
    // Clase concreta que implementa la interfaz IFabricaPersonaje.
    // Aquí se aplica el patrón Abstract Factory.
    // Esta clase concreta es responsable de crear objetos relacionados (armas, armaduras y habilidades)
    // que pertenecen a un tema o estilo específico (en este caso, personajes modernos).
    public class FabricaPersonajeModerno : IFabricaPersonajes
    {
        // Método que crea y devuelve un arma futurista
        public Arma CrearArma(string tipoArma)
        {
            switch (tipoArma)
            {
                case "Arma De Fuego":
                    return new ArmaDeFuego();
                case "Pistola Semiautomática":
                    return new PistolaSemiautomatica();
                case "Revolver":
                    return new Revolver();
                default:
                    throw new ArgumentException("Tipo de arma no válido");
            }

        }

        // Método que crea y devuelve una armadura futurista
        public Armadura CrearArmadura(string tipoArmadura)
        {
            switch (tipoArmadura)
            {
                case "Chaleco Antibalas":
                    return new ChalecoAntibalas();
                case "Traje Táctico":
                    return new TrajeTactico();
                case "Casco Con Visor":
                    return new CascoVisor();
                default:
                    throw new ArgumentException("Tipo de armadura no válido");
            }

        }

        // Método que crea y devuelve una habilidad futurista
        public Habilidad CrearHabilidad(string tipoHabilidad)
        {
            switch (tipoHabilidad)
            {
                case "Disparo Preciso":
                    return new DisparoPreciso();
                case "Rayo Energía":
                    return new RayoEnergia();
                case "Curación Rápida":
                    return new CuracionRapida();
                default:
                    throw new ArgumentException("Tipo de habilidad no válida");
            }
        }
    }
}

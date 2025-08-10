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
    // que pertenecen a un tema o estilo específico (en este caso, personajes futuristas).
    public class FabricaPersonajeFuturista : IFabricaPersonajes
    {
        // Método que crea y devuelve un arma futurista
        public Arma CrearArma(string tipoArma)
        {
            switch (tipoArma)
            {
                case "Arma Láser":
                    return new ArmaLaser();
                case "Arma De Energía":
                    return new ArmaEnergia();
                case "Dron":
                    return new Dron();
                default:
                    throw new ArgumentException("Tipo de arma no válido");
            }
             
        }

        // Método que crea y devuelve una armadura futurista
        public Armadura CrearArmadura(string tipoArmadura)
        {
            switch (tipoArmadura)
            {
                case "Armadura Diamante":
                    return new ArmaduraDiamante();
                case "Armadura Energía":
                    return new ArmaduraEnergia();
                case "Armadura De Camuflaje":
                    return new ArmaduraCamuflaje();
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
                case "Golpe De Fuerza":
                    return new GolpeFuerza();
                case "Regeneración Rápida":
                    return new RegeneracionRapida();
                default:
                    throw new ArgumentException("Tipo de habilidad no válida");
            }
        }

    }
}

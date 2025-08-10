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
    // que pertenecen a un tema o estilo específico (en este caso, personajes medievales).
    public class FabricaPersonajeMedieval : IFabricaPersonajes
    {
        // Método que crea y devuelve un arma futurista
        public Arma CrearArma(string tipoArma)
        {
            switch (tipoArma)
            {
                case "Espada":
                    return new Katana();
                case "Arco":
                    return new Arco();
                case "Hacha":
                    return new Hacha();
                default:
                    throw new ArgumentException("Tipo de arma no válido");
            }

        }

        // Método que crea y devuelve una armadura futurista
        public Armadura CrearArmadura(string tipoArmadura)
        {
            switch (tipoArmadura)
            {
                case "Armadura De Cuero":
                    return new ArmaduraCuero();
                case "Armadura Metal":
                    return new ArmaduraMetal();
                case "Escudo Redondo":
                    return new EscudoRedondo();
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
                case "Estocada Rápida":
                    return new EstocadaRapida();
                default:
                    throw new ArgumentException("Tipo de habilidad no válida");
            }
        }

    }
}

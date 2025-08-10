using CreacionPersonajesVideojuego.ProductosAbstractos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionPersonajesVideojuego
{
    // Fábrica Abstracta
    // Interfaz que define una fábrica abstracta para la creación de personajes
    // Este diseño permite la creación de familias de objetos relacionados sin
    // especificar sus clases concretas
    public interface IFabricaPersonajes
    {
        // Estos métodos deben ser implementados por cualquier clase que
        // herede de esta interfaz

        // Método para crear un objeto de tipo Arma.
        Arma CrearArma(string tipoArma);

        // Método para crear un objeto de tipo Armadura
        Armadura CrearArmadura(string tipoArmadura);

        // Método para crear un objeto de tipo Habilidad
        Habilidad CrearHabilidad(string tipoHabilidad);
    }
}

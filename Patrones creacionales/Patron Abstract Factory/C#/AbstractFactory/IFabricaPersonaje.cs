using System.Collections.Generic;
using System;
using AbstractFactory.ProductosAbstractos;

namespace AbstractFactory
{
    // Fábrica Abstracta
    // Interfaz que define una fábrica abstracta para la creación de personajes
    // Este diseño permite la creación de familias de objetos relacionados sin
    // especificar sus clases concretas
    public interface IFabricaPersonaje
    {
        
        // Estos métodos deben ser implementados por cualquier clase que
        // herede de esta interfaz

        // Método para crear un objeto de tipo Arma.
        Arma CrearArma();

        // Método para crear un objeto de tipo Armadura
        Armadura CrearArmadura();

        // Método para crear un objeto de tipo Habilidad
        Habilidad CrearHabilidad();
    }
}
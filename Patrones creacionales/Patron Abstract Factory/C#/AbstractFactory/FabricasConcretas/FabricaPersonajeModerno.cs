using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;
using AbstractFactory.ProductosConcretos.Armaduras;
using AbstractFactory.ProductosConcretos.Armas;
using AbstractFactory.ProductosConcretos.Habilidades;

namespace AbstractFactory.FabricasConcretas
{
    // Clase concreta que implementa la interfaz IFabricaPersonaje.
    class FabricaPersonajeModerno : IFabricaPersonaje
    {
        // Método que crea y devuelve un arma futurista
        public Arma CrearArma() => new ArmaDeFuego();

        // Método que crea y devuelve una armadura futurista
        public Armadura CrearArmadura() => new ArmaduraEnergia();

        // Método que crea y devuelve una habilidad futurista
        public Habilidad CrearHabilidad() => new RayoEnergia();
    }
}
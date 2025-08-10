using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;
using AbstractFactory.ProductosConcretos.Armaduras;
using AbstractFactory.ProductosConcretos.Armas;
using AbstractFactory.ProductosConcretos.Habilidades;

namespace AbstractFactory.FabricasConcretas
{
    // Clase concreta que implementa la interfaz IFabricaPersonaje.
    class FabricaPersonajeFuturista : IFabricaPersonaje
    {
        // Método que crea y devuelve un arma futurista
        public Arma CrearArma() => new ArmaLaser();

        // Método que crea y devuelve una armadura futurista
        public Armadura CrearArmadura() => new ArmaduraDiamante();

        // Método que crea y devuelve una habilidad futurista
        public Habilidad CrearHabilidad() => new DisparoPreciso();
    }
}
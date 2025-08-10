using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;

namespace AbstractFactory.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    class ArmaduraEnergia : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Armadura De Energía";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 30;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 150;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 5;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Un campo de energía que protege al portador de ataques mágicos" +
        " y físicos. Ideal para personajes con habilidades mágicas, esta armadura se adapta a los ataques.";
    }
}
using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;

namespace AbstractFactory.ProductosConcretos.Armaduras
{
    // Clase concreta que hereda de Armadura y representa una armadura específica 
    class ArmaduraMetal : Armadura
    {
        // Sobrescribe el método para devolver el nombre de la armadura
        public override string NombreArmadura() => "Armadura de metal";

        // Sobrescribe el método para devolver el valor de defensa de la armadura
        public override int Defensa() => 15;

        // Sobrescribe el método para devolver la durabilidad de la armadura
        public override int Durabilidad() => 100;

        // Sobrescribe el método para devolver el nivel requerido para usar la armadura
        public override int NivelRequerido() => 2;

        // Sobrescribe el método para devolver una descripción detallada de la armadura
        public override string Descripcion() => "Una armadura pesada hecha de placas metálicas. Ofrece " +
        "la mejor protección contra ataques físicos, ideal para guerreros de primera línea. ";
    }
}
using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;

namespace AbstractFactory.ProductosConcretos.Habilidades
{
    // Clase concreta que hereda de Habilidad y representa una habilidad específica    
    class RayoEnergia : Habilidad
    {
        // Sobrescribe el método para devolver el nombre de la habilidad
        public override string NombreHabilidad() => "Rayo de energia";

        // Sobrescribe el método para devolver la descripción de la habilidad
        public override string Descripcion() => "Un ataque mágico que lanza un rayo de energía" +
        " hacia el enemigo, con la posibilidad de aturdirlo.";

        // Sobrescribe el método para devolver el poder de la habilidad
        public override int Poder() => 60;
    }
}
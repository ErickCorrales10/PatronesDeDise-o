using System;
using System.Collections.Generic;
using AbstractFactory.ProductosAbstractos;

namespace AbstractFactory.ProductosConcretos.Habilidades
{
    // Clase concreta que hereda de Habilidad y representa una habilidad específica    
    class DisparoPreciso : Habilidad
    {
        // Sobrescribe el método para devolver el nombre de la habilidad
        public override string NombreHabilidad() => "Disparo Preciso";

        // Sobrescribe el método para devolver la descripción de la habilidad
        public override string Descripcion() => "Un tiro bien apuntado que aumenta la " +
        "probabilidad de hacer un golpe crítico.";

        // Sobrescribe el método para devolver el poder de la habilidad
        public override int Poder() => 70;
    }
}
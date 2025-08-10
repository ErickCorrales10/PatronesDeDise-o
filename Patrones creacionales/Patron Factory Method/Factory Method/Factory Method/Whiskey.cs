using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory_Method;

namespace Factory_Method
{
    class Whiskey : BebidaConAlcohol
    {
        // Sobre escribiendo el método para llenar los campos de la clase padre
        public override void LlenarCampos()
        {
            NombreBebida = "Jack Daniel's Tennessee Whiskey";
            TipoAlcohol = "Whiskey";
            PorcentajeAlcohol = 40;
            Volumen = 700;
        }

        // Sobre escribiendo el método para mostrar la manera en la que se sirve la bebida
        public override void Servir() => Console.WriteLine("\n\tEl Whiskey se sirve en un vaso bajo " +
            "con hielo\n");

        // Sobre escribiendo el método para mostrar la posible mezcla de bebidas
        public override void Mezclar(string otraBebida) => Console.WriteLine($"\tMezclando whiskey " +
            $"con {otraBebida}.");
    }
}

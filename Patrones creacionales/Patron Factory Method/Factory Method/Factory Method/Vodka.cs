using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory_Method;

namespace Factory_Method
{
    class Vodka : BebidaConAlcohol
    {
        // Sobre escribiendo el método para llenar los campos de la clase padre
        public override void LlenarCampos()
        {
            NombreBebida = "Absolut Vodka";
            TipoAlcohol = "Vodka";
            PorcentajeAlcohol = 40;
            Volumen = 750;
        }

        // Sobre escribiendo el método para mostrar la manera en la que se sirve la bebida
        public override void Servir() => Console.WriteLine("\n\tEl Vodka se puede servir en un vaso " +
            "corto con hielo.\n");

        // Sobre escribiendo el método para mostrar la posible mezcla de bebidas
        public override void Mezclar(string otraBebida) => Console.WriteLine($"\tMezclando vodka con {otraBebida} " +
            $"para un cocktail");
    }
}

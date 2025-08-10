using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory_Method;

namespace Factory_Method
{
    class Tequila : BebidaConAlcohol
    {
        // Sobre escribiendo el método para llenar los campos de la clase padre
        public override void LlenarCampos()
        {
            NombreBebida = "Tequila Don Julio Blanco";
            TipoAlcohol = "Tequila";
            PorcentajeAlcohol = 40;
            Volumen = 750;
        }

        // Sobre escribiendo el método para mostrar la manera en la que se sirve la bebida
        public override void Servir() => Console.WriteLine("\n\tEl Tequila se sirve en un caballito " +
            "con sal y limón.\n");

        // Sobre escribiendo el método para mostrar la posible mezcla de bebidas
        public override void Mezclar(string otraBebida) => Console.WriteLine($"\tMezclando tequila con {otraBebida} " +
            $"para un preparar una paloma.");
    }
}

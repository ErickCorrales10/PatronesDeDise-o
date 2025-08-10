using Factory_Method;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    class VinoTinto:BebidaConAlcohol
    {
        // Sobre escribiendo el método para llenar los campos de la clase padre
        public override void LlenarCampos()
        {
            NombreBebida = "Vino Tinto";
            TipoAlcohol = "Vino";
            PorcentajeAlcohol = 12;
            Volumen = 750;
        }

        // Sobre escribiendo el método para mostrar la manera en la que se sirve la bebida
        public override void Servir() => Console.WriteLine("\n\tEl Vino Tinto se suele servir en una" +
            " copa de cristal.\n");

        // Sobre escribiendo el método para mostrar la posible mezcla de bebidas
        public override void Mezclar(string otraBebida) => Console.WriteLine($"\tNo se recomienda mezclar vino tinto " +
            $"con {otraBebida} ");
    }
}

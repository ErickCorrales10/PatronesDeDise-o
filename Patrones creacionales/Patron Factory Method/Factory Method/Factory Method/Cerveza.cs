using Factory_Method;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    class Cerveza : BebidaConAlcohol
    {
        // Sobre escribiendo el método para llenar los campos de la clase padre
        public override void LlenarCampos() 
        {
            NombreBebida = "Cerveza Artesanal";
            TipoAlcohol = "Cerveza";
            PorcentajeAlcohol = 10;
            Volumen = 910;
        }

        // Sobre escribiendo el método para mostrar la manera en la que se sirve la bebida
        public override void Servir() => Console.WriteLine("\n\tLa cerveza artesanal se sirve en un " +
            "vaso de pint.\n");

        // Sobre escribiendo el método para mostrar la posible mezcla de bebidas
        public override void Mezclar(string otraBebida) => Console.WriteLine($"\tMezclando cerveza artesanal con {otraBebida}" +
            $" para crear una nueva bebida.");
    }
}

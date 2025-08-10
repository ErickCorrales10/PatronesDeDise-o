using Factory_Method;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    // Clase responsable de crear instancias de diferentes tipos de bebidas alcohólicas
    class Creadora
    {
        // Constantes que representan diferentes tipos de bebidas
        public const int VINO_TINTO = 1;
        public const int CERVEZA = 2;
        public const int VODKA = 3;
        public const int WHISKEY = 4;
        public const int TEQUILA = 5;

        // Método estático que crea una bebida en función del tipo proporcionado
        public static BebidaConAlcohol CreadoraBebida(int Tipo)
        {
            // Se utiliza un switch para determinar qué tipo de bebida crear
            switch (Tipo)
            {
                case VINO_TINTO:
                    return new VinoTinto();
                case CERVEZA:
                    return new Cerveza();
                case VODKA:
                    return new Vodka();
                case WHISKEY:
                    return new Whiskey();
                case TEQUILA:
                    return new Tequila();
                default:
                    return null;
            }
        }
    }
}

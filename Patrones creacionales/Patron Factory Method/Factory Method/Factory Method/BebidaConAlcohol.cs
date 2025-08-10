using Factory_Method;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    // Clase abstracta que define la estructura para bebidas alcohólicas
    public abstract class BebidaConAlcohol
    {
        // Propiedades de la clase abstracta
        public string ?NombreBebida { get; set; }
        public string ?TipoAlcohol { get; set; }
        public int Volumen {  get; set; }
        public int PorcentajeAlcohol { get; set; }

        // Métodos abstractos para ser implementando en las subclases
        public abstract void LlenarCampos();
        public abstract void Servir();
        public abstract void Mezclar(string otraBebida);

        // Métodos no abstractos
        public void MostrarInformacion()
        {
            Console.WriteLine($"\tNombre Bebida: {NombreBebida}\n\tTipo: {TipoAlcohol}\n" +
                $"\tPorcentaje de alcohol: {PorcentajeAlcohol}\n\tVolumen: {Volumen} ml");

            Console.WriteLine("\n\t¿Es una bebida fuerte? (Porcentaje De Alcohol superior a 15): " +
                $"{BebidaFuerte()}");
            Console.WriteLine($"\n\tEl porcentaje de alcohol por botella es de: {CalcularAlcohol()}");
        }
        public double CalcularAlcohol() => PorcentajeAlcohol * Volumen;
        public string BebidaFuerte() => PorcentajeAlcohol > 15 ? "Es una bebida fuerte" : "No es una bebida fuerte";
        
    }
}

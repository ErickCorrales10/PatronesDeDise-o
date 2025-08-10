using System;

namespace PatronPrototipo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AutoPrototype prototipoFocus = new FocusPrototype();
            AutoPrototype prototipoJeep = new JeepPrototype();
            AutoPrototype prototipoRv4 = new Rv4Prototype();

            // Focus
            AutoPrototype FocusDeportivo = prototipoFocus.Clone();
            FocusDeportivo.Modelo = "Deportivo SRC";
            FocusDeportivo.Color = "Negro";
            Console.WriteLine(FocusDeportivo.VerAuto());

            AutoPrototype FocusOne = prototipoFocus.Clone();
            FocusOne.Modelo = "one PLus";
            FocusOne.Color = "Rojo";
            Console.WriteLine(FocusOne.VerAuto());

            // Jeep
            AutoPrototype GranCherokee = prototipoJeep.Clone();
            GranCherokee.Modelo = "Gran Cherokee SR1";
            GranCherokee.Color = "Blanco con negro";
            Console.WriteLine(GranCherokee.VerAuto());

            AutoPrototype CompassCherokee = prototipoJeep.Clone();
            CompassCherokee.Modelo = "Compass";
            CompassCherokee.Color = "Blanco";
            Console.WriteLine(CompassCherokee.VerAuto());

            // Rv4
            AutoPrototype Rv4 = prototipoRv4.Clone();
            Rv4.Modelo = "Deportivo SRC";
            Rv4.Color = "Negro";
            Console.WriteLine(Rv4.VerAuto());

            AutoPrototype Rv4B = prototipoRv4.Clone();
            Rv4B.Modelo = "one PLus";
            Rv4B.Color = "Rojo";
            Console.WriteLine(Rv4B.VerAuto());

        }
    }
}

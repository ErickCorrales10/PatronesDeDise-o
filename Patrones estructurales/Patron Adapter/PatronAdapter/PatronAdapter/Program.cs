using System;
using System.Collections.Generic;

namespace PatronAdapter
{
    class Program
    {
        public static void Main(string[] args)
        {
            // Usar el CsvAdapter para manejar archivos CSV.
            // Se crea una instancia del adaptador que implementa la interfaz ILectorAchivos.
            ILectorAchivos csvAdapter = new CsvAdapter();
            Cliente csvArchivo = new Cliente(csvAdapter);
            csvArchivo.MostrarArchivo("archivo.csv");
            csvArchivo.GuardarArchivo("archivo.csv", "Nombre, Edad\nErick, 20\nJosé, 35\n\n\n");


            // Usar el JsonAdapter para manejar archivos JSON.
            ILectorAchivos jsonAdapter = new JsonAdapter();
            Cliente jsonManager = new Cliente(jsonAdapter);
            jsonManager.MostrarArchivo("archivo.json");
            jsonManager.GuardarArchivo("archivo.json", "{\"Nombre\": \"Erick\", \"Edad\": 20}\n\n\n");

            // Usar el XmlAdapter para manejar archivos JSON.
            ILectorAchivos xmlAdapter = new XmlAdapter();
            Cliente xmlManager = new Cliente(xmlAdapter);
            xmlManager.MostrarArchivo("archivo.xml");
            xmlManager.GuardarArchivo("archivo.xml", "<Persona><Nombre>Erick</Nombre><Edad>20</Edad></Persona>\n\n\n");


        }
    }


}
           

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
            csvArchivo.MostrarArchivo("..\\..\\..\\..\\..\\Product_v6.csv");
            csvArchivo.GuardarArchivo("..\\..\\..\\..\\..\\Product_v61.csv", "Nombre, Edad\nErick, 20\nJosé, 35\n\n\n");

            // Usar el JsonAdapter para manejar archivos JSON.
            ILectorAchivos jsonAdapter = new JsonAdapter();
            Cliente jsonManager = new Cliente(jsonAdapter);
            jsonManager.MostrarArchivo("..\\..\\..\\..\\..\\colores.json");
            jsonManager.GuardarArchivo("..\\..\\..\\..\\..\\colores1.json", "{\"rojo\":\"#f00\",\r\n    \"verde\":\"#0f0\",\r\n    \"azul\":\"#00f\",\r\n    \"cyan\":\"#0ff\",\r\n    \"magenta\":\"#f0f\",\r\n    \"amarillo\":\"#ff0\",\r\n}\n\n\n");

            // Usar el XmlAdapter para manejar archivos JSON.
            ILectorAchivos xmlAdapter = new XmlAdapter();
            Cliente xmlManager = new Cliente(xmlAdapter);
            xmlManager.MostrarArchivo("..\\..\\..\\..\\..\\ejemplo.xml");
            xmlManager.GuardarArchivo("..\\..\\..\\..\\..\\ejemplo1.xml", "<Persona><Nombre>Erick</Nombre><Edad>20</Edad></Persona>\n\n\n");


        }
    }


}
           

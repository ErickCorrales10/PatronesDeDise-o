using System; 
using System.Collections.Generic; 

namespace PatronComposite
{
    class Program
    {
        static void Main(string[] args) 
        {
            // Crear objetos individuales del mapa
            ObjetoMapa arbol = new ObjetoMapa("Árbol", "Vegetación", 10, 20);
            ObjetoMapa puente = new ObjetoMapa("Puente", "Construcción", 5, 15); 
            ObjetoMapa enemigo = new ObjetoMapa("Duende", "Enemigo", 15, 25); 
            ObjetoMapa casa = new ObjetoMapa("Casa", "Construcción", 30, 50);
            ObjetoMapa rio = new ObjetoMapa("Río", "Cuerpo de agua", 7, 15); 

            // Crear una subregión y agregar componentes
            Region subRegionNorte = new Region("Subregión Norte"); 
            subRegionNorte.AgregarElemento(arbol); 
            subRegionNorte.AgregarElemento(enemigo); 

            Region subRegionSur = new Region("Subregión Sur"); 
            subRegionSur.AgregarElemento(casa); 
            subRegionSur.AgregarElemento(puente); 
            subRegionSur.AgregarElemento(arbol); 
            subRegionSur.AgregarElemento(rio);

            // Crear la región principal y agrega las subregiones creadas
            Region regionPrincipal = new Region("Región Principal"); 
            regionPrincipal.AgregarElemento(subRegionNorte); 
            regionPrincipal.AgregarElemento(subRegionSur); 

            // Dibujar el mapa completo
            regionPrincipal.Dibujar(); // Llama al método para dibujar todos los elementos de la región principal.

            // Actualizar el mapa completo
            regionPrincipal.Actualizar(); // Llama al método para actualizar todos los elementos de la región principal.

            // Mostrar detalles de todos los elementos en el mapa
            regionPrincipal.MostrarDetalles(); // Muestra los detalles de todos los elementos en la región principal.
        }
    }
}

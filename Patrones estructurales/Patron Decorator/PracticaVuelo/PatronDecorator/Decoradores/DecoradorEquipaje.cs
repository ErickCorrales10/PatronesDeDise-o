namespace PatronDecorator
{
    // Clase que representa un decorador para añadir opciones de equipaje a un vuelo
    // Hereda de la clase VueloDecorator, permitiendo agregar características a un vuelo existente
    public class DecoradorEquipaje : VueloDecorator
    {
        // Variable estática que almacena el resultado de la selección del equipaje
        private string resultado = MenuEquipaje.SeleccionMenu();

        // Constructor que inicializa el decorador con el vuelo que se desea agregar las características
        public DecoradorEquipaje(Vuelo vuelo) : base(vuelo){ }

        // Propiedad Costo que sobrescribe la propiedad Costo de la clase base
        // Se añaden las características de equipaje según el resultado de la selección
        public override double Costo
        {
            get
            {
                if (resultado == "De 0 a 23kg - $400")
                    return _vuelo.Costo + 400;

                else if (resultado == "De 23kg a 32kg - $500")
                    return _vuelo.Costo + 500;

                else if (resultado == "De 32kg a 50kg - $1000")
                    return _vuelo.Costo + 1000;

                else if (resultado == "Hasta 158 cm (suma de largo + ancho + alto) - $500")
                    return _vuelo.Costo + 500;

                else if (resultado == "Hasta 200 cm - $800")
                    return _vuelo.Costo + 800;

                else if (resultado == "Si excede las dimensiones estándar - $1400")
                    return _vuelo.Costo + 1400;

                else if (resultado == "Hasta 7 kg y dimensiones de 55 cm x 40 cm x 20 cm - $10")
                    return _vuelo.Costo + 10;

                else if (resultado == "Hasta 10 kg y dimensiones de 55 cm x 40 cm x 25 cm - $200")
                    return _vuelo.Costo + 200;

                else if (resultado == "Una Maleta Facturada - $300")
                    return _vuelo.Costo + 300;

                else if (resultado == "Dos Maletas Facturadas - $540")
                    return _vuelo.Costo + 540;

                else if (resultado == "Tres Maletas Facturadas - $630")
                    return _vuelo.Costo + 630;

                else 
                    return _vuelo.Costo;
            }
        } 

        // Método que devuelve una descripción del vuelo con las características adicionales
        public override string Descripcion()
        { 
            if (resultado != "Nada" && resultado != "")
                return $"{_vuelo.Descripcion()}\n" + 
                        $"\t\tAgregando equipaje: {resultado}";

            else 
                return $"{_vuelo.Descripcion()}";
        }
    }
}
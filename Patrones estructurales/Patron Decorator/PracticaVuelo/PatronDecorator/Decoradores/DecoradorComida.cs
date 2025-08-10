namespace PatronDecorator
{
    // Clase que representa un decorador para añadir opciones de comida a un vuelo
    // Hereda de la clase VueloDecorator, permitiendo agregar características a un vuelo existente
    public class DecoradorComida : VueloDecorator
    {
        // Variable estática que almacena el resultado de la selección de la comida
        private string resultado = MenuComida.SeleccionMenu();

        // Constructor que inicializa el decorador con el vuelo que se desea agregar las características
        public DecoradorComida(Vuelo vuelo) : base(vuelo){ }

        // Propiedad Costo que sobrescribe la propiedad Costo de la clase base
        // Se añaden las características de comida según el resultado de la selección
        public override double Costo
        {
            get
            {
                if (resultado == "Pizza, Papas y Soda - $500")
                    return _vuelo.Costo + 500;

                else if (resultado == "Ensalada César, Barrita Granola y Agua Mineral - $600")
                    return _vuelo.Costo + 600;

                else if (resultado == "Sándwich de Pollo, Chips y Jugo de Naranja - $400")
                    return _vuelo.Costo + 400;

                else if (resultado == "Plato de Pasta, Pan con Mantequilla y Vino - $800")
                    return _vuelo.Costo + 800;

                else if (resultado == "Agua Mineral - $45")
                    return _vuelo.Costo + 45;

                else if (resultado == "Jugo de Naranja - $63")
                    return _vuelo.Costo + 63;

                else if (resultado == "Café - $45")
                    return _vuelo.Costo + 45;

                else if (resultado == "Té Frío - $45")
                    return _vuelo.Costo + 45;

                else if (resultado == "Refresco - $45")
                    return _vuelo.Costo + 45;

                else if (resultado == "Sándwich de Pollo - $90")
                    return _vuelo.Costo + 90;

                else if (resultado == "Ensalada César - $90")
                    return _vuelo.Costo + 90;

                else if (resultado == "Plato de Pasta - $108")
                    return _vuelo.Costo + 108;

                else if (resultado == "Hamburguesa con Tocino - $100")
                    return _vuelo.Costo + 100;

                else if (resultado == "Nueces Mixtas - $90")
                    return _vuelo.Costo + 90;

                else if (resultado == "Galletas Saladas - $54")
                    return _vuelo.Costo + 54;

                else if (resultado == "Barritas de Granola - $63")
                    return _vuelo.Costo + 63;

                else if (resultado == "Palomitas de Maíz - $70")
                    return _vuelo.Costo + 70;

                else 
                    return _vuelo.Costo;
            }
        } 

        // Método que devuelve una descripción del vuelo con las características adicionales
        public override string Descripcion()
        { 
            if (resultado != "Nada" && resultado != "")
                return $"{_vuelo.Descripcion()}\n" + 
                        $"\t\tAgregando comida: {resultado}";

            else 
                return $"{_vuelo.Descripcion()}";
        }
    }
}
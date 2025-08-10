namespace PatronDecorator
{
    // Clase que representa un decorador para añadir opciones de asiento a un vuelo
    // Hereda de la clase VueloDecorator, permitiendo agregar características a un vuelo existente
    public class DecoradorAsiento : VueloDecorator
    {
        // Variable estática que indica si se ha seleccionado un asiento. 
        public static bool asientoSeleccionado = false;

        // Variable estática que almacena el resultado de la selección del asiento
        private string resultado;

        // Constructor que inicializa el decorador con el vuelo que se desea agregar las características
        public DecoradorAsiento(Vuelo vuelo) : base(vuelo)
        {
            resultado = MenuAsiento.SeleccionMenu();
            if (resultado != "Nada" && resultado != "")
                asientoSeleccionado = true;
        }


        // Propiedad Costo que sobrescribe la propiedad Costo de la clase base
        // Se añaden las características de asiento según el resultado de la selección
        public override double Costo
        {
            get
            {
                if (resultado == "Asiento Económico - $2000")
                    return _vuelo.Costo + 2000;

                else if (resultado == "Asiento Premium - $3500")
                    return _vuelo.Costo + 3500;

                else if (resultado == "Asiento Clase Ejecutiva - $5000")
                    return _vuelo.Costo + 5000;

                else if (resultado == "Asiento Primera Clase - $10000")
                    return _vuelo.Costo + 10000;

                else if (resultado == "Asiento en Salida de Emergencia - $2400")
                    return _vuelo.Costo + 2400;

                else
                    return _vuelo.Costo;
            }
        } 

        // Método que devuelve una descripción del vuelo con las características adicionales
        public override string Descripcion()
        { 
            if (resultado != "Nada" && resultado != "")
                return $"{_vuelo.Descripcion()}\n" + 
                        $"\t\tAgregando asiento: {resultado}";

            else 
                return $"{_vuelo.Descripcion()}";
        }
    }
}
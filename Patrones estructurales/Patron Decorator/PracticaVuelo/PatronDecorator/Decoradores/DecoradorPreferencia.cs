namespace PatronDecorator
{
    // Clase que representa un decorador para añadir opciones de preferencia al abordar a un vuelo
    // Hereda de la clase VueloDecorator, permitiendo agregar características a un vuelo existente
    public class DecoradorPreferencia : VueloDecorator
    {
        // Variable estática que indica si se ha seleccionado una preferencia 
        public static bool preferenciaSeleccionada = false;

        // Variable estática que almacena el resultado de la selección de la preferencia
        private string resultado;


        // Constructor que inicializa el decorador con el vuelo que se desea agregar las características
        public DecoradorPreferencia(Vuelo vuelo) : base(vuelo)
        {
            resultado = MenuPreferencia.SeleccionMenu();
            if (resultado != "Nada" && resultado != "")
                preferenciaSeleccionada = true;
        }

        // Propiedad Costo que sobrescribe la propiedad Costo de la clase base
        // Se añaden las características de preferencia según el resultado de la selección
        public override double Costo
        {
            get
            {
                if (resultado == "Embarque Prioritario - $350")
                    return _vuelo.Costo + 350;

                else if (resultado == "Embarque por filas - $75")
                    return _vuelo.Costo + 75;

                else if (resultado == "Embarque de Grupo - $150")
                    return _vuelo.Costo + 150;

                else if (resultado == "Embarque sin Asignación - $0")
                    return _vuelo.Costo;

                else
                    return _vuelo.Costo;
            }
        } 

        // Método que devuelve una descripción del vuelo con las características adicionales
        public override string Descripcion()
        { 
            if (resultado != "Nada" && resultado != "")
                return $"{_vuelo.Descripcion()}\n" + 
                        $"\t\tAgregando preferencia de abordaje: {resultado}";

            else 
                return $"{_vuelo.Descripcion()}";
        }
    }
}
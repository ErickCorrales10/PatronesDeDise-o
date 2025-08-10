namespace PatronCommand
{
    public class LightOnCommand : ICommand
    {
        private Light _light; // Referencia al receptor (Light)

        // Constructor que recibe el objeto Light
        public LightOnCommand(Light light) => _light = light; // Inicializa la referencia al receptor

        // Implementación del método Execute para encender la luz
        public void Execute() => _light.TurnOn(); // Encendemos la luz
        
    }
}
using System.Windows.Input;

namespace PatronCommand
{
    public class LightOffCommand : ICommand
    {
        private Light _light; // Referencia al receptor (Light)

        // Constructor que recibe el objeto Light
        public LightOffCommand(Light light) => _light = light;

        // Implementación del método Execute para apagar la luz
        public void Execute() => _light.TurnOff(); // Llama al método TurnOff del receptor

    }
    
}
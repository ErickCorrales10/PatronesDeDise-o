using System.Windows.Input;

namespace PatronCommand
{
    public class RemoteControl
    {
        private ICommand? _command; // Referencia al comando actual

        // Método para establecer el comando que se va a ejecutar
        public void SetCommand(ICommand command) => _command = command; // Asigna el comando a la referencia _command

        // Método para ejecutar el comando establecido
        public void PressButton()
        {
            if (_command != null)
                _command.Execute(); // Llama al método Execute del comando actual
        }
    }
}

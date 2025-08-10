using System.Windows.Input;

namespace PatronCommand 
{

    // Clase cliente que crea y utiliza los comandos y el invocador
    class Program
    {
        static void Main(string[] args)
        {
            Light livingRoomLight = new Light(); // Crea una instancia de Light

            // Crea comandos concretos para encender y apagar la luz, pasándole el receptor (livingRoomLight)
            ICommand lightOn = new LightOnCommand(livingRoomLight);
            ICommand lightOff = new LightOffCommand(livingRoomLight);

            RemoteControl remote = new RemoteControl(); // Crea una instancia de RemoteControl

            remote.SetCommand(lightOn); // Establece el comando para encender la luz
            remote.PressButton(); // Ejecuta el comando, salida: La luz está encendida
            remote.SetCommand(lightOff); // Ejecuta el comando para apagar la luz
            remote.PressButton(); // Ejecuta el comando, salida: La luz está apagada
        }
    }
}
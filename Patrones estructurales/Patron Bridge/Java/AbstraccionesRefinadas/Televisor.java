package AbstraccionesRefinadas; 

// Importación de la clase abstracta AudioDevice.
import AbstraccionPrincipal.*; 
// Importación de la interfaz del implementador que define el modo de audio.
import Implementador.*; 

// Clase que representa un televisor como dispositivo de audio (Concrete Abstraction).
public class Televisor extends AudioDevice {
    
    // Constructor que recibe un modo de audio y lo pasa al constructor de la superclase.
    public Televisor(InterfazAudioMode audioMode) {
        super(audioMode); // Llama al constructor de la clase base AudioDevice para inicializar el modo de audio.
    }

    // Método que sobrescribe el comportamiento del uso del dispositivo.
    @Override
    public void useDevice() {
        System.out.println("Usando Televisor..."); 
        super.useDevice(); // Llama al método useDevice() de la superclase, que invoca los métodos del modo de audio.
    }
}

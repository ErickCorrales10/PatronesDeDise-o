package AbstraccionesRefinadas;

// Importación de la clase abstracta AudioDevice.
import AbstraccionPrincipal.*;
// Importación de la interfaz del implementador que define el modo de audio.
import Implementador.*;

// Clase que representa unos Auriculares como dispositivo de audio (Concrete Abstraction).
public class Auriculares extends AudioDevice {

    // Constructor que recibe un modo de audio y lo pasa al constructor de la superclase.
    public Auriculares(InterfazAudioMode audioMode) {
        super(audioMode);
    }


    // Método que sobrescribe el comportamiento del uso del dispositivo.
    @Override
    public void useDevice() {
        System.out.println("Usando Auriculares...");
        super.useDevice();
    }
}

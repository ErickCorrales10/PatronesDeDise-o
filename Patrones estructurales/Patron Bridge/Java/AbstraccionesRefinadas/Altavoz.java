package AbstraccionesRefinadas;

// Importación de la clase abstracta AudioDevice.
import AbstraccionPrincipal.*;
// Importación de la interfaz del implementador que define el modo de audio.
import Implementador.*;

// Clase que representa un altavoz como dispositivo de audio (Concrete Abstraction).
public class Altavoz extends AudioDevice {

    // Constructor que recibe un modo de audio y lo pasa al constructor de la superclase.
    public Altavoz(InterfazAudioMode audioMode) {
        super(audioMode);
    }

    // Método que sobrescribe el comportamiento del uso del dispositivo.
    @Override
    public void useDevice() {
        System.out.println("Usando Altavoz...");
        super.useDevice();
    }
}

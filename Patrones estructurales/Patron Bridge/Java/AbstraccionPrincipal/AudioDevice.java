package AbstraccionPrincipal;

import Implementador.*;

// Clase abstracta que representa un dispositivo de audio (Abstraction).
public abstract class AudioDevice {
    protected InterfazAudioMode audioMode; // Referencia a un objeto que implementa la interfaz de modo de audio.

    // Constructor que recibe un modo de audio, permitiendo que los dispositivos de audio usen diferentes modos.
    public AudioDevice(InterfazAudioMode audioMode) {
        this.audioMode = audioMode; // Inicializa la referencia al modo de audio.
    }

    // Método que permite utilizar el dispositivo, invocando métodos del modo de audio.
    public void useDevice() {
        audioMode.play();   
        audioMode.quitar(); 
        audioMode.pause(); 
    }
}

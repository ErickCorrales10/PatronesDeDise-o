package ImplementadoresConcretos;

// Importación de la interfaz del implementador, que define los métodos que deben implementarse.
import Implementador.*;

// Implementación concreta del modo estéreo (Concrete Implementor)
public class ModoEstereo implements InterfazAudioMode {
    // Método para reproducir audio en modo estéreo.
    @Override
    public void play() {
        System.out.println("\tReproduciendo en modo estéreo");
    }

    // Método para pausar el audio en modo estéreo.
    @Override
    public void pause() {
        System.out.println("\tPausando el audio en modo estéreo");
    }

    // Método para desactivar el audio en modo estéreo.
    @Override
    public void quitar() {
        System.out.println("\tQuitando el audio en modo estéreo");
    }
}

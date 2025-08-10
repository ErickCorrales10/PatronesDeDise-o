package ImplementadoresConcretos;

// Importación de la interfaz del implementador, que define los métodos que deben implementarse.
import Implementador.*; 

// Implementación concreta del modo envolvente (Concrete Implementor)
public class ModoEnvolvente implements InterfazAudioMode {
    
    // Método para reproducir audio en modo envolvente.
    @Override
    public void play() {
        System.out.println("\tReproduciendo el audio en modo envolvente..."); 
    }

    // Método para pausar el audio en modo envolvente.
    @Override
    public void pause() {
        System.out.println("\tPausando el audio en modo envolvente..."); 
    }

    // Método para quitar el audio en modo envolvente.
    @Override
    public void quitar() {
        System.out.println("\tQuitando el audio en modo envolvente...");
    }
}

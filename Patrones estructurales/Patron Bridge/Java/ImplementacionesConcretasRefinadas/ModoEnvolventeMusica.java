package ImplementacionesConcretasRefinadas; 

// Importación de la clase concreta de modo envolvente para heredar de ella.
import ImplementadoresConcretos.*; 

// Implementación refinada del modo envolvente específicamente para música.
public class ModoEnvolventeMusica extends ModoEnvolvente {
    
    // Método para reproducir audio en modo de música envolvente.
    @Override
    public void play() {
        System.out.println("\tReproduciendo en modo de música envolvente..."); 
        System.out.println("\t\tAdicionando efectos especiales..."); 
    }

    // Método para pausar el audio en modo de música envolvente.
    @Override
    public void pause() {
        System.out.println("\tPausando el modo de música envolvente..."); 
    }

    // Método para quitar el audio en modo de música envolvente.
    @Override
    public void quitar() {
        System.out.println("\tDesactivando el modo de música envolvente..."); 
    }
}

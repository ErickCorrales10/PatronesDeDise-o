package ImplementacionesConcretasRefinadas;

import ImplementadoresConcretos.*;

public class ModoEnvolventeAuriculares extends ModoEnvolvente {

    // Método para reproducir audio en modo de música envolvente para auriculares.
    @Override
    public void play() {
        System.out.println("\tReproduciendo en modo envolvente para auriculares...");
        super.play();
    }

    // Método para pausar audio en modo de música envolvente para auriculares.
    @Override
    public void pause() {
        System.out.println("\tPausando el modo envolvente para auriculares...");
        super.pause();
    }

    // Método para desactivar audio en modo de música envolvente para auriculares.
    @Override
    public void quitar() {
        System.out.println("\tDesactivando el modo envolvente para auriculares...");
        super.quitar();
    }
}

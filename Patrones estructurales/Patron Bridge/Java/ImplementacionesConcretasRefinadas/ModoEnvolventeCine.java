package ImplementacionesConcretasRefinadas;

import ImplementadoresConcretos.*;

public class ModoEnvolventeCine extends ModoEnvolvente {

    // Método para reproducir audio en modo de música envolvente de cine.
    @Override
    public void play() {
        System.out.println("\tActivando el modo envolvente de cine");
        super.play();
    }

    // Método para pausar el audio en modo de música envolvente de cine.
    @Override
    public void pause() {
        System.out.println("\tPausando el modo envolvente de cine");
    }

    // Método para quitar el audio en modo de música envolvente de cine.
    @Override
    public void quitar() {
        System.out.println("\tDesactivando el modo envolvente de cine");
        super.quitar();
    }
    
}

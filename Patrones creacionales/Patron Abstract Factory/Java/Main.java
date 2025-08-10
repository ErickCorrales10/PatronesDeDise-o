
import FabricasConcretas.FabricaPersonajeFuturista;
import FabricasConcretas.FabricaPersonajeMedieval;
import FabricasConcretas.FabricaPersonajeModerno;
import Interface.IFabricaPersonaje;
import CrearPersonaje.*;


class Main{
    public static void main(String[] args) {
        System.out.println("\n\t\tCreando personaje Moderno...\n\n");
        IFabricaPersonaje fabricaModerna = new FabricaPersonajeModerno();
        CrearPersonaje personajeModerno = new CrearPersonaje(fabricaModerna);
        personajeModerno.mostrarPersonaje();

        System.out.println("\n\t\tCreando personaje Medieval...\n\n");
        IFabricaPersonaje fabricaMedieval = new FabricaPersonajeMedieval();
        CrearPersonaje personajeMedieval = new CrearPersonaje(fabricaMedieval);
        personajeMedieval.mostrarPersonaje();

        System.out.println("\n\t\tCreando personaje Futurista...\n\n");
        IFabricaPersonaje fabricaFuturista = new FabricaPersonajeFuturista();
        CrearPersonaje personajeFuturista = new CrearPersonaje(fabricaFuturista);
        personajeFuturista.mostrarPersonaje();
        

    }
}
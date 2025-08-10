import java.util.*;

// Importación de clases que representan la abstracción y sus implementaciones.

import AbstraccionPrincipal.*; // Paquete que contiene la interfaz principal de la abstracción.
import AbstraccionesRefinadas.*; // Paquete que contiene las implementaciones refinadas de la abstracción.
import ImplementacionesConcretasRefinadas.*; // Paquete que contiene las implementaciones concretas refinadas.
import Implementador.*; // Paquete que contiene la interfaz del implementador.
import ImplementadoresConcretos.*; // Paquete que contiene las implementaciones concretas del implementador.

class Program {
    public static void main(String[] args) {

        Scanner scanner = new Scanner(System.in); // Se crea un objeto Scanner para leer la entrada del usuario.

        // Se crean diferentes modos de audio que representan las implementaciones concretas de la interfaz InterfazAudioMode.
        InterfazAudioMode modoEstereo = new ModoEstereo(); 
        InterfazAudioMode modoEnvolvente = new ModoEnvolvente(); 
        InterfazAudioMode modoEnvolventeCine = new ModoEnvolventeCine();
        InterfazAudioMode modoEnvolventeMusica = new ModoEnvolventeMusica();
        InterfazAudioMode modoEnvolventeAuriculares = new ModoEnvolventeAuriculares();

        // Se crean instancias de dispositivos de audio, cada uno asociado a un modo de audio específico.
        Altavoz altavoz = new Altavoz(modoEnvolvente); 
        Auriculares auricular = new Auriculares(modoEstereo);
        Televisor tv = new Televisor(modoEnvolventeCine); 
        Altavoz altavoz2 = new Altavoz(modoEnvolventeMusica);
        Auriculares auricular2 = new Auriculares(modoEnvolventeAuriculares); 

        // Se crea una lista para almacenar los dispositivos de audio.
        List<AudioDevice> listaDispositivos = new ArrayList<AudioDevice>();

        // Se añaden los dispositivos a la lista.
        listaDispositivos.add(altavoz);
        listaDispositivos.add(auricular);
        listaDispositivos.add(tv);
        listaDispositivos.add(altavoz2);
        listaDispositivos.add(auricular2);

        // Se itera sobre cada dispositivo en la lista.
        for (AudioDevice dispositivo : listaDispositivos) {
            dispositivo.useDevice(); 
            scanner.nextLine(); 
        }

        scanner.close();
    }
}

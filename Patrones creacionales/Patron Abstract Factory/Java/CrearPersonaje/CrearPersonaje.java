package CrearPersonaje;

import Interface.IFabricaPersonaje;
import ProductosAbstractos.*;

public class CrearPersonaje {

    private Arma arma;
    private Armadura armadura;
    private Habilidad habilidad;


    public CrearPersonaje(IFabricaPersonaje fabrica)
    {
        arma = fabrica.crearArma();
        armadura = fabrica.crearArmadura();
        habilidad = fabrica.crearHabilidad();
    }
    public void mostrarPersonaje() {
        System.out.println(
            "\n\t\tArma\n\n" +
            "Nombre del arma: " + arma.nombreArma() + "\n" +
            "Daño causado: " + arma.danioArma() + "\n" +
            "Habilidad del arma: " + arma.habilidadArma() + "\n" +
            "Descripción del arma: " + arma.descripcion() + "\n"
            );

        System.out.println(
            "\n\t\tArmadura\n\n" +
            "Nombre de la armadura: " + armadura.nombreArmadura() + "\n" +
            "Defensa de la armadura: " + armadura.defensa() + "\n" +
            "Durabilidad de la armadura: " + armadura.durabilidad() + "\n" +
            "Nivel requerido para obtener la armadura: " + armadura.nivelRequerido() + "\n" +
            "Descripción del armadura: " + armadura.descripcion() + "\n"
            );

        System.out.println(
            "\n\t\tHabilidad\n\n" +
            "Nombre de su habilidad: " + habilidad.nombreHabilidad() + "\n" +
            "Poder de daño: " + habilidad.poder() + "\n" +
            "Descripción de la habilidad: " + habilidad.descripcion() + "\n"
            );
    }
}

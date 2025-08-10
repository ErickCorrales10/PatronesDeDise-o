package ProductosConcretos.Habilidades;

import ProductosAbstractos.Habilidad;

public class CuracionRapida extends Habilidad {
    @Override
    public String nombreHabilidad() {
        return "Curación Rápida";
    }

    @Override
    public int poder() {
        return 50;
    }

    @Override
    public String descripcion() {
        return "Una habilidad que permite al jugador " +
        " recuperar salud rápidamente.";
    }
}

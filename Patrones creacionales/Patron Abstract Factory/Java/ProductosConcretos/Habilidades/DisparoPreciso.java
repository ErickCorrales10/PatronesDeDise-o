package ProductosConcretos.Habilidades;

import ProductosAbstractos.Habilidad;

public class DisparoPreciso extends Habilidad{
    @Override
    public String nombreHabilidad() {
        return "Disparo Preciso";
    }

    @Override
    public int poder() {
        return 70;
    }

    @Override
    public String descripcion() {
        return "Un tiro bien apuntado que aumenta la " +
        "probabilidad de hacer un golpe crítico.";
    }
}

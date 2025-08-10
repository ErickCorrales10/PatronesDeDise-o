package ProductosConcretos.Habilidades;

import ProductosAbstractos.Habilidad;

public class RayoEnergia extends Habilidad{
    @Override
    public String nombreHabilidad() {
        return "Rayo Energía";
    }

    @Override
    public int poder() {
        return 60;
    }

    @Override
    public String descripcion() {
        return "Un ataque mágico que lanza un rayo de energía" +
        " hacia el enemigo, con la posibilidad de aturdirlo.";
    }
}
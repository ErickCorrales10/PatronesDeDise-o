package ProductosConcretos.Armas;

import ProductosAbstractos.Arma;

public class ArmaDeFuego extends Arma{
    @Override
    public String nombreArma() {
        return "Arma de Fuego";
    }

    @Override
    public int danioArma() {
        return 30;
    }

    @Override
    public String habilidadArma() {
        return "Blast - Dispara una salva que inflige daño a todos los enemigos en un área cercana.";
    }

    @Override
    public String descripcion() {
        return "Un arma de fuego de corto alcance que dispara múltiples proyectiles." +
        " Efectiva en combates cercanos, causando daño masivo a varios enemigos.";
    }
}

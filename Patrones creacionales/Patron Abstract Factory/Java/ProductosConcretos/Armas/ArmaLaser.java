package ProductosConcretos.Armas;

import ProductosAbstractos.Arma;

public class ArmaLaser extends Arma{
    @Override
    public String nombreArma() {
        return "Arma Láser";
    }

    @Override
    public int danioArma() {
        return 40;
    }

    @Override
    public String habilidadArma() {
        return "Charged Shot - Permite cargar un disparo que inflige el doble de daño.";
    }
    
    @Override
    public String descripcion() {
        return "Un arma futurista que dispara rayos láser. Ofrece alta precisión y daño," +
        " ideal para guerreros que luchan a distancia.";
    }
}

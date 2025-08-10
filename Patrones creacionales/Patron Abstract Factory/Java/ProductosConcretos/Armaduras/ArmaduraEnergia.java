package ProductosConcretos.Armaduras;

import ProductosAbstractos.Armadura;

public class ArmaduraEnergia extends Armadura {
    @Override
    public String nombreArmadura() {
        return "Armadura de Energía";
    }

    @Override
    public int defensa() {
        return 30;
    }

    @Override
    public int durabilidad() {
        return 150;
    }

    @Override
    public int nivelRequerido() {
        return 5;
    }

    @Override
    public String descripcion() {
        return "Un campo de energía que protege al portador de ataques mágicos" +
        " y físicos. Ideal para personajes con habilidades mágicas, esta armadura se adapta a los ataques.";
    }
}

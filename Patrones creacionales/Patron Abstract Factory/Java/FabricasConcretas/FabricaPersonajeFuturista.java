package FabricasConcretas;

import Interface.*;
import ProductosAbstractos.*;
import ProductosConcretos.Armaduras.ArmaduraDiamante;
import ProductosConcretos.Armas.ArmaLaser;
import ProductosConcretos.Habilidades.DisparoPreciso;

public class FabricaPersonajeFuturista implements IFabricaPersonaje {
    @Override
    public Arma crearArma() {
        return new ArmaLaser();
    }

    @Override
    public Armadura crearArmadura() {
        return new ArmaduraDiamante();
    }

    @Override
    public Habilidad crearHabilidad() {
        return new DisparoPreciso();
    }
    
}

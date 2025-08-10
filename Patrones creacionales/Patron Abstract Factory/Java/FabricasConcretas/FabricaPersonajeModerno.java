package FabricasConcretas;

import Interface.*;
import ProductosAbstractos.*;
import ProductosConcretos.Armaduras.ArmaduraEnergia;
import ProductosConcretos.Armas.ArmaDeFuego;
import ProductosConcretos.Habilidades.RayoEnergia;

public class FabricaPersonajeModerno implements IFabricaPersonaje {
    @Override
    public Arma crearArma() {
        return new ArmaDeFuego();
    }

    @Override
    public Armadura crearArmadura() {
        return new ArmaduraEnergia();
    }

    @Override
    public Habilidad crearHabilidad() {
        return new RayoEnergia();
    }
    
}

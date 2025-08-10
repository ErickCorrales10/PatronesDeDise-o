package FabricasConcretas;

import Interface.*;
import ProductosAbstractos.*;
import ProductosConcretos.Armaduras.ArmaduraMetal;
import ProductosConcretos.Armas.Katana;
import ProductosConcretos.Habilidades.CuracionRapida;

public class FabricaPersonajeMedieval implements IFabricaPersonaje {
    @Override
    public Arma crearArma() {
        return new Katana();
    }

    @Override
    public Armadura crearArmadura() {
        return new ArmaduraMetal();
    }

    @Override
    public Habilidad crearHabilidad() {
        return new CuracionRapida();
    }
    
}

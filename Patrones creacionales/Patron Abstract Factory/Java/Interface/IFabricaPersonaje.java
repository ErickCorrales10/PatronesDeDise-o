package Interface;

import ProductosAbstractos.*;

public interface IFabricaPersonaje {
    Arma crearArma();
    Armadura crearArmadura();
    Habilidad crearHabilidad();
    
}

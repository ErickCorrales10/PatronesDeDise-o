package ProductosConcretos.Armaduras;

import ProductosAbstractos.Armadura;

public class ArmaduraMetal extends Armadura {
    @Override
    public String nombreArmadura() {
        return "Armadura de Metal";
    }

    @Override
    public int defensa() {
        return 15;
    }

    @Override
    public int durabilidad() {
        return 100;
    }

    @Override
    public int nivelRequerido() {
        return 2;
    }

    @Override
    public String descripcion() {
        return "Una armadura pesada hecha de placas metálicas. Ofrece " +
        "la mejor protección contra ataques físicos, ideal para guerreros de primera línea. ";
    }
}

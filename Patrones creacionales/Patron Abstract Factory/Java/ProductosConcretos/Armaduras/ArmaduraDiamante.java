package ProductosConcretos.Armaduras;

import ProductosAbstractos.Armadura;

public class ArmaduraDiamante extends Armadura {
    @Override
    public String nombreArmadura() {
        return "Armadura de diamante";
    }

    @Override
    public int defensa() {
        return 50;
    }

    @Override
    public int durabilidad() {
        return 200;
    }

    @Override
    public int nivelRequerido() {
        return 10;
    }

    @Override
    public String descripcion() {
        return "Una armadura forjada a partir de diamantes pulidos, " +
        "que brilla intensamente y refleja la luz. Ofrece una defensa excepcional contra ataques físicos" +
        " y mágicos, convirtiéndola en una de las mejores armaduras del juego. Su resistencia y durabilidad" +
        " son insuperables, lo que la convierte en la elección perfecta para los guerreros más poderosos que" +
        " buscan la máxima protección sin comprometer su estilo.";
    }
}

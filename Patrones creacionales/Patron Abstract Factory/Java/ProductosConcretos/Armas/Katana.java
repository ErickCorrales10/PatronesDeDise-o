package ProductosConcretos.Armas;

import ProductosAbstractos.Arma;

public class Katana extends Arma{
    @Override
    public String nombreArma() {
        return "Katana";
    }

    @Override
    public int danioArma() {
        return 20;
    }

    @Override
    public String habilidadArma() {
        return "Corte - Una técnica que permite al portador desenvainar la katana y atacar en un solo movimiento rápido.";
    }

    @Override
    public String descripcion() {
        return "Una espada japonesa de hoja curva, conocida por su afilado" +
        " corte y su diseño elegante. La katana es ideal para guerreros que valoran la velocidad y la precisión, " +
        "permitiendo ataques rápidos y letales.";
    }
}

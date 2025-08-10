public class MotorDiesel extends Motor {
    @Override
    public void acelerar() {
        System.out.println("Acelerando el motor Diesel");
    }

    @Override
    public void arrancar() {
        System.out.println("Arrancar el motor de Diesel");
    }

    @Override
    public void cargarCombustible() {
        System.out.println("Cargar combustible al motor Diesel");
    }

    @Override
    public void detener() {
        System.out.println("Detener el motor Diesel");
    }
}
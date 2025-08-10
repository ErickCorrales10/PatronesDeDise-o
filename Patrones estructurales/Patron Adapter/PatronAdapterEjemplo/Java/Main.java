class Main {
    public static void main(String [] args) {
        Motor motor2 = new MotorDiesel();
        motor2.arrancar();
        motor2.acelerar();
        motor2.detener();
        motor2.cargarCombustible();

        Motor motor3 = new MotorElectricoAdapter();
        motor3.arrancar();
        motor3.acelerar();
        motor3.detener();
        motor3.cargarCombustible();
    }
}

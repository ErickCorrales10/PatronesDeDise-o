public class MotorElectricoAdapter extends Motor
{
    MotorElectrico motorElectrico1 = new MotorElectrico();
    
    @Override
    public void acelerar()
    {
        motorElectrico1.mover();
    }

    @Override
    public void arrancar()
    {
        motorElectrico1.conectado();
        motorElectrico1.activar();
    }

    @Override
    public void cargarCombustible()
    {
        motorElectrico1.enchufar();
    }

    @Override
    public void detener()
    {
        motorElectrico1.desactivar();
        motorElectrico1.parar();
    }
}
public class MotorElectrico{

    boolean _conectado;
    boolean _activo;
    boolean _moviendo;

    public void conectado() {
        if (_conectado)
            System.out.println("No es posible conectar un motor eléctrico YA CONECTADO");
        else
        {
            _conectado = true;
            System.out.println("MOTOR CONECTADO");
        }
    }

    public void activar() {
        if (!_conectado)
            System.out.println("No podemos activar un motor NO CONECTADO");
        else
        {
            _activo = true;
            System.out.println("MOTOR ACTIVADO");
        }
    }

    public void mover() {
        if (_conectado && _activo)
        {
            _moviendo = true;
            System.out.println("MOVIENDO el vehículo con motor Eléctrico");
        }
        else
            System.out.println("El motor deberá estar previamente CONECTADO y ACTIVO");
        
    }

    public void parar() {
        if (_moviendo)
        {
            _moviendo = false;
            System.out.println("Parando el vehículo Electríco");
        }
        else
            System.out.println("Imposible parar el vehículo Electrico, NO ESTA EN MOVIMIENTO");
    }

    public void desconectar()
    {
        if (_conectado)
            System.out.println("Motor eléctrico Desconectado");
        else
            System.out.println("Imposible desconectar el motor eléctrio ");
    }

    public void desactivar() {
        if (_activo)
            System.out.println("Motor eléctrico Desactivado");
        else
            System.out.println("Imposible desactivar el motor eléctrio ");
    }

    public void enchufar() {
        if (!_activo)
        {
            _activo = false;
            System.out.println("Motor eléctrico Cargando batería.....");
        }
        else
            System.out.println("Imposible enchufar un motor eléctrio en modo Activo");
    }
}
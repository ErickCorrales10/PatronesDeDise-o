using System;
public class DatabaseConfig
{
    // variable privada y estática que mantiene la única instancia de la clase DatabaseConfig
    private static DatabaseConfig ?_instance;

    // Objeto para sincronización en ambientes multi-hilo
    private static readonly object _lock = new object();

    // Propiedades de configuración de la base de datos
    public string ConnectionString 
    { 
        get; 
        private set; 
    }
    public string DatabaseName 
    { 
        get; 
        private set; 
    }


    //El constructor privado asegura que no se pueda crear una nueva instancia
    //desde fuera de la clase DatabaseConfig.
    //Aquí es donde se inicializan las propiedades de configuración,
    //como la cadena de conexión y el nombre de la base de datos.

    private DatabaseConfig()
    {
        // Configuración hipotetica de una base de datos
        // En una aplicación real, estos valores podrían venir de un archivo de configuración o variables de entorno
        ConnectionString = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";
        DatabaseName = "myDataBase";
        Console.WriteLine("Configuración de base de datos cargada.");
    }

    // Propiedad pública para acceder a la instancia única
    // _instance Proporciona acceso global a la instancia única de DatabaseConfig.
    // La creación de la instancia es segura en un entorno multihilo
    // esto es por el uso del bloque lock.
    public static DatabaseConfig Instance
    {
        get
        {
            // Comprobar si la instancia ya existe
            if (_instance == null)
            {
                // Sincronización para manejar acceso en entornos multi-hilo
                lock (_lock)
                {
                    // Re-chequeo en caso de que otra hebra haya creado la instancia
                    if (_instance == null)
                    {
                        _instance = new DatabaseConfig();
                    }
                }
            }
            return _instance;
        }
    }

    //Método que permite mostrar la configuración actual de la BD.
    public void DisplayConfig()
    {
        Console.WriteLine($"Connection String: {ConnectionString}");
        Console.WriteLine($"Database Name: {DatabaseName}");
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Intentar obtener la instancia única del DatabaseConfig
        DatabaseConfig config1 = DatabaseConfig.Instance;
        DatabaseConfig config2 = DatabaseConfig.Instance;
        Console.WriteLine("¿Las instancias son iguales?: ");

        //Verifica que ambas apuntan a la misma instancia.
        //Luego, se utiliza esta instancia para mostrar la configuración de la BD.
        Console.WriteLine(ReferenceEquals(config1, config2));
        Console.WriteLine("Despliega los datos de la Configuración #1: ");
        // Mostrar la configuración
        config1.DisplayConfig();
        Console.WriteLine("Despliega los datos de la Configuración #2: ");
        // Alternativamente, también se puede usar config2 para mostrar la configuración, ya que es la misma instancia
        config2.DisplayConfig();
    }
}

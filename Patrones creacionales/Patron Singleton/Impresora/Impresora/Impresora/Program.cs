using System;
public class ConfiguracionImpresora
{
    // Variable que matiene la única instancia de la clase
    private static ConfiguracionImpresora ?s_instance;

    // Objeto estático para sincronización en ambientes multi-hilo
    private static readonly object _lock = new object();

    // Propiedades de la clase
    public string NombreImpresora { get; private set; }
    public string ModeloImpresora { get; private set; }
    public string MarcaImpresora { get; private set; }
    public string DireccionIP { get; private set; }
    public string CapacidadPapel { get; private set; }

    // Constructor privado de la clase
    private ConfiguracionImpresora()
    {
        NombreImpresora = "Impresora de Erick";
        ModeloImpresora = "HP LaserJet Pro MFP";
        MarcaImpresora = "HP";
        DireccionIP = "192.168.1.45";
        CapacidadPapel = "350 hojas";
        Console.WriteLine("\n\n\t\tImpresora configurada correctamente");
    }

   // Campo estático que permite acceder a la instancia de la clase
    public static ConfiguracionImpresora InstanciaImpresora
    {
        get
        {
            if (s_instance == null)
            {
                lock (_lock)
                {
                    if (s_instance == null)
                    {
                        s_instance = new ConfiguracionImpresora();
                    }
                }
            }
            return s_instance;
        }
    }

    // Método para mostrar las propiedades de la clase con sus valores
    public void MostrarConfiguracion()
    {
        Console.WriteLine($"\t\tNombre de la impresora: {NombreImpresora}");
        Console.WriteLine($"\t\tModelo de la impresora: {ModeloImpresora}");
        Console.WriteLine($"\t\tMarca de la impresora: {MarcaImpresora}");
        Console.WriteLine($"\t\tDirección IP de la impresora: {DireccionIP}");
        Console.WriteLine($"\t\tCapacidad de papel de la impresora: {CapacidadPapel}");
    }
}


// Clase principal para ejecutar el programa
class Program
{
    static void Main(string[] args)
    {
        // Creación de la instancia de la clase
        ConfiguracionImpresora impresora = ConfiguracionImpresora.InstanciaImpresora;

        Console.WriteLine("\n\n\tDatos de la Configuración de la impresora: \n\n");

        // Llamada al méetodo para mostrar los datos de la clase
        impresora.MostrarConfiguracion();

    }
}

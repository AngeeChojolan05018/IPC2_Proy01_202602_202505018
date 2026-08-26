using IPC2_Proy01_202602_202505018.TDA;

class Program
{
    static SistemaControl sistema = new SistemaControl();

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine();
            Console.WriteLine("=== CHAPIN WARRIORS · SISTEMA DE CONTROL ===");
            Console.WriteLine("1. Cargar archivo de configuración (XML)");
            Console.WriteLine("2. Ver ciudades y robots cargados");
            Console.WriteLine("3. Planificar misión de rescate");
            Console.WriteLine("4. Planificar misión de extracción de recurso");
            Console.WriteLine("5. Generar reporte Graphviz de la última ruta");
            Console.WriteLine("6. Salir");
            Console.Write("Opción: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CargarArchivo();
                    break;

                case "2":
                    sistema.Listar();
                    break;

                case "3":
                    PlanificarMision("rescate");
                    break;

                case "4":
                    PlanificarMision("extraccion");
                    break;

                case "5":
                    sistema.GenerarReporte();
                    break;

                case "6":
                    salir = true;
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }

    static void CargarArchivo()
{
    Console.WriteLine();
    Console.WriteLine("=== CARGAR CONFIGURACIÓN ===");

    Console.Write("Ingrese la ruta del archivo XML: ");

    string? ruta = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(ruta))
    {
        Console.WriteLine("Ruta inválida.");
        return;
    }

    try
    {
        LectorConfiguracion lector = new LectorConfiguracion();

        lector.Cargar(ruta, sistema);

        Console.WriteLine("Configuración cargada correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error al cargar el archivo XML:");
        Console.WriteLine(ex.Message);
    }
}

    static void PlanificarMision(string tipo)
    {
        MatrizCiudad ciudad = sistema.SeleccionarCiudad();

        if (ciudad == null)
        {
            return;
        }

        Robot robot = sistema.SeleccionarRobot(tipo);

        if (robot == null)
        {
            return;
        }

        NodoCelda entrada = sistema.SeleccionarEntrada(ciudad);

        if (entrada == null)
        {
            Console.WriteLine("No se encontró un punto de entrada.");
            return;
        }

        NodoCelda objetivo =
            sistema.SeleccionarObjetivo(ciudad, tipo);

        if (objetivo == null)
        {
            return;
        }

        ListaSimple<NodoCelda> ruta =
            new BuscadorRuta(ciudad).Buscar(
                entrada,
                objetivo,
                robot
            );

        if (ruta == null)
        {
            Console.WriteLine("Misión Imposible");
            return;
        }

        sistema.ImprimirRuta(
            ruta,
            tipo,
            objetivo
        );
    }
}
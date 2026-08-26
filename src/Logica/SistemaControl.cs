using IPC2_Proy01_202602_202505018.TDA;

public class SistemaControl
{
    private ListaSimple<MatrizCiudad> ciudades;
    private ListaSimple<Robot> robots;

    private ListaSimple<NodoCelda>? ultimaRuta;
    private string ultimoTipo = "";
    private NodoCelda? ultimoObjetivo;

    public SistemaControl()
    {
        ciudades = new ListaSimple<MatrizCiudad>();
        robots = new ListaSimple<Robot>();
    }

    public void AgregarCiudad(MatrizCiudad ciudad)
    {
        ciudades.Insertar(ciudad);
    }

    public void AgregarRobot(Robot robot)
    {
        robots.Insertar(robot);
    }

    // Muestra las ciudades y robots actualmente cargados
    public void Listar()
{
    int contador = 1;

    Console.WriteLine();
    Console.WriteLine("=== CIUDADES CARGADAS ===");

    if (ciudades.Cantidad == 0)
    {
        Console.WriteLine("No hay ciudades cargadas.");
    }
    else
    {
        Nodo<MatrizCiudad>? actualCiudad = ciudades.Primero;

        while (actualCiudad != null)
        {
            MatrizCiudad ciudad = actualCiudad.Dato;

            Console.WriteLine(
                contador + ". " +
                ciudad.Nombre +
                " (" + ciudad.Filas + "x" + ciudad.Columnas + ")"
            );

            actualCiudad = actualCiudad.Siguiente;
            contador++;
        }
    }

    Console.WriteLine();
    Console.WriteLine("=== ROBOTS CARGADOS ===");

    if (robots.Cantidad == 0)
    {
        Console.WriteLine("No hay robots cargados.");
    }
    else
    {
        Nodo<Robot>? actualRobot = robots.Primero;
        contador = 1;

        while (actualRobot != null)
        {
            Robot robot = actualRobot.Dato;

            Console.WriteLine(
                contador + ". " +
                robot.Nombre +
                " - " +
                robot.Tipo
            );

            if (robot is ChapinFighter fighter)
            {
                Console.WriteLine(
                    "   Capacidad: " + fighter.Capacidad
                );
            }

            actualRobot = actualRobot.Siguiente;
            contador++;
        }
    }

    Console.WriteLine();
}
    // Permite seleccionar una ciudad
    public MatrizCiudad SeleccionarCiudad()
    {
        if (ciudades.Cantidad == 0)
        {
            Console.WriteLine("No hay ciudades cargadas.");
            return null!;
        }

        Console.WriteLine();
        Console.WriteLine("=== SELECCIONAR CIUDAD ===");

        Nodo<MatrizCiudad>? actual = ciudades.Primero;
        int numero = 1;

        while (actual != null)
        {
            Console.WriteLine(
                numero + ". " + actual.Dato.Nombre
            );

            actual = actual.Siguiente;
            numero++;
        }

        Console.Write("Seleccione una ciudad: ");

        if (!int.TryParse(Console.ReadLine(), out int opcion))
        {
            Console.WriteLine("Opción inválida.");
            return null!;
        }

        MatrizCiudad? ciudadSeleccionada =
            ciudades.ObtenerEn(opcion - 1);

        if (ciudadSeleccionada == null)
        {
            Console.WriteLine("Ciudad inválida.");
            return null!;
        }

        return ciudadSeleccionada;
    }

    // Selecciona un robot según el tipo de misión
    public Robot SeleccionarRobot(string tipo)
    {
        Console.WriteLine();
        Console.WriteLine("=== SELECCIONAR ROBOT ===");

        Nodo<Robot>? actual = robots.Primero;

        ListaSimple<Robot> disponibles =
            new ListaSimple<Robot>();

        int numero = 1;

        while (actual != null)
        {
            Robot robot = actual.Dato;

            bool disponible = false;

            if (tipo == "rescate" &&
                robot is ChapinRescue)
            {
                disponible = true;
            }

            if (tipo == "extraccion" &&
                robot is ChapinFighter)
            {
                disponible = true;
            }

            if (disponible)
            {
                disponibles.Insertar(robot);

                Console.WriteLine(
                    numero + ". " +
                    robot.Nombre +
                    " - " +
                    robot.Tipo
                );

                if (robot is ChapinFighter fighter)
                {
                    Console.WriteLine(
                        "   Capacidad: " +
                        fighter.Capacidad
                    );
                }

                numero++;
            }

            actual = actual.Siguiente;
        }

        if (disponibles.Cantidad == 0)
        {
            Console.WriteLine(
                "No hay robots disponibles para esta misión."
            );

            return null!;
        }

        Console.Write("Seleccione un robot: ");

        if (!int.TryParse(Console.ReadLine(), out int opcion))
        {
            Console.WriteLine("Opción inválida.");
            return null!;
        }

        Robot? seleccionado =
            disponibles.ObtenerEn(opcion - 1);

        if (seleccionado == null)
        {
            Console.WriteLine("Robot inválido.");
            return null!;
        }

        return seleccionado;
    }

    // Busca la entrada E de la ciudad
    public NodoCelda SeleccionarEntrada(MatrizCiudad ciudad)
    {
        for (int fila = 1; fila <= ciudad.Filas; fila++)
        {
            for (int columna = 1;
                 columna <= ciudad.Columnas;
                 columna++)
            {
                NodoCelda? celda =
                    ciudad.Obtener(fila, columna);

                if (celda != null && celda.EsEntrada)
                {
                    return celda;
                }
            }
        }

        return null!;
    }

    // Busca los objetivos de la misión
    public NodoCelda SeleccionarObjetivo(
        MatrizCiudad ciudad,
        string tipo)
    {
        ListaSimple<NodoCelda> objetivos =
            new ListaSimple<NodoCelda>();

        for (int fila = 1; fila <= ciudad.Filas; fila++)
        {
            for (int columna = 1;
                 columna <= ciudad.Columnas;
                 columna++)
            {
                NodoCelda? celda =
                    ciudad.Obtener(fila, columna);

                if (celda == null)
                    continue;

                if (tipo == "rescate" && celda.EsCivil)
                {
                    objetivos.Insertar(celda);
                }

                if (tipo == "extraccion" && celda.EsRecurso)
                {
                    objetivos.Insertar(celda);
                }
            }
        }

        if (objetivos.Cantidad == 0)
        {
            Console.WriteLine(
                "No hay objetivos para esta misión."
            );

            return null!;
        }

        // Si solamente hay uno, no se pregunta
        if (objetivos.Cantidad == 1)
        {
            return objetivos.ObtenerEn(0)!;
        }

        Console.WriteLine();
        Console.WriteLine("=== SELECCIONAR OBJETIVO ===");

        Nodo<NodoCelda>? actual =
            objetivos.Primero;

        int numero = 1;

        while (actual != null)
        {
            NodoCelda celda = actual.Dato;

            Console.WriteLine(
                numero +
                ". Fila " +
                celda.Fila +
                ", Columna " +
                celda.Columna
            );

            actual = actual.Siguiente;
            numero++;
        }

        Console.Write("Seleccione un objetivo: ");

        if (!int.TryParse(Console.ReadLine(), out int opcion))
        {
            Console.WriteLine("Opción inválida.");
            return null!;
        }

        NodoCelda? seleccionado =
            objetivos.ObtenerEn(opcion - 1);

        return seleccionado!;
    }

    // Guarda e imprime la ruta encontrada
    public void ImprimirRuta(
        ListaSimple<NodoCelda> ruta,
        string tipo,
        NodoCelda objetivo)
    {
        ultimaRuta = ruta;
        ultimoTipo = tipo;
        ultimoObjetivo = objetivo;

        Console.WriteLine();
        Console.WriteLine("=== RUTA ENCONTRADA ===");

        for (int i = 0; i < ruta.Cantidad; i++)
        {
            NodoCelda? celda = ruta.ObtenerEn(i);

            if (celda == null)
                continue;

            Console.WriteLine(
                "Paso " +
                (i + 1) +
                ": Fila " +
                celda.Fila +
                ", Columna " +
                celda.Columna +
                ", Contenido '" +
                celda.Contenido +
                "'"
            );
        }

        Console.WriteLine(
            "Cantidad de pasos: " +
            ruta.Cantidad
        );

        Console.WriteLine();
    }

    public void GenerarReporte()
    {
        if (ultimaRuta == null)
        {
            Console.WriteLine(
                "No existe una ruta para generar reporte."
            );

            return;
        }

        Console.WriteLine(
            "La última ruta está disponible para generar el reporte."
        );

        Console.WriteLine(
            "Tipo de misión: " +
            ultimoTipo
        );

        if (ultimoObjetivo != null)
        {
            Console.WriteLine(
                "Objetivo: Fila " +
                ultimoObjetivo.Fila +
                ", Columna " +
                ultimoObjetivo.Columna
            );
        }
    }
}
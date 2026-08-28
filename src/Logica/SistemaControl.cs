using IPC2_Proy01_202602_202505018.TDA;

namespace ChapinWarriorsGUI
{
    public class SistemaControl
    {
        private ListaSimple<MatrizCiudad> ciudades;
        private ListaSimple<Robot> robots;

        private ResultadoMision? ultimaMision;

        public SistemaControl()
        {
            ciudades =
                new ListaSimple<MatrizCiudad>();

            robots =
                new ListaSimple<Robot>();

            ultimaMision = null;
        }

        // AGREGAR DATOS

        public void AgregarCiudad(
            MatrizCiudad ciudad)
        {
            ciudades.Insertar(ciudad);
        }

        public void AgregarRobot(
            Robot robot)
        {
            robots.Insertar(robot);
        }

        // CANTIDADES

        public int CantidadCiudades
        {
            get
            {
                return ciudades.Cantidad;
            }
        }

        public int CantidadRobots
        {
            get
            {
                return robots.Cantidad;
            }
        }

        // OBTENER CIUDAD

        public MatrizCiudad? ObtenerCiudad(
            int indice)
        {
            return ciudades.ObtenerEn(indice);
        }

        // OBTENER ROBOT

        public Robot? ObtenerRobot(
            int indice)
        {
            return robots.ObtenerEn(indice);
        }

        // INFORMACIÓN

        public string ObtenerInformacion()
        {
            string informacion = "";

            informacion +=
                "=== CIUDADES CARGADAS ===\r\n\r\n";

            if (ciudades.Cantidad == 0)
            {
                informacion +=
                    "No hay ciudades cargadas.\r\n";
            }
            else
            {
                Nodo<MatrizCiudad>? actualCiudad =
                    ciudades.Primero;

                int numero = 1;

                while (actualCiudad != null)
                {
                    MatrizCiudad ciudad =
                        actualCiudad.Dato;

                    informacion +=
                        numero +
                        ". " +
                        ciudad.Nombre +
                        " (" +
                        ciudad.Filas +
                        "x" +
                        ciudad.Columnas +
                        ")\r\n";

                    numero++;

                    actualCiudad =
                        actualCiudad.Siguiente;
                }
            }

            informacion +=
                "\r\n=== ROBOTS CARGADOS ===\r\n\r\n";

            if (robots.Cantidad == 0)
            {
                informacion +=
                    "No hay robots cargados.\r\n";
            }
            else
            {
                Nodo<Robot>? actualRobot =
                    robots.Primero;

                int numero = 1;

                while (actualRobot != null)
                {
                    Robot robot =
                        actualRobot.Dato;

                    informacion +=
                        numero +
                        ". " +
                        robot.Nombre +
                        " - " +
                        robot.Tipo;

                    if (robot is ChapinFighter fighter)
                    {
                        informacion +=
                            " - Capacidad: " +
                            fighter.Capacidad;
                    }

                    informacion += "\r\n";

                    numero++;

                    actualRobot =
                        actualRobot.Siguiente;
                }
            }

            return informacion;
        }

        // OBTENER UNA ENTRADA

        public NodoCelda? ObtenerEntrada(
            MatrizCiudad ciudad)
        {
            for (int fila = 1;
                 fila <= ciudad.Filas;
                 fila++)
            {
                for (int columna = 1;
                     columna <= ciudad.Columnas;
                     columna++)
                {
                    NodoCelda? celda =
                        ciudad.Obtener(
                            fila,
                            columna
                        );

                    if (celda != null &&
                        celda.EsEntrada)
                    {
                        return celda;
                    }
                }
            }

            return null;
        }

        // OBTENER TODAS LAS ENTRADAS

        public ListaSimple<NodoCelda> ObtenerEntradas(
            MatrizCiudad ciudad)
        {
            ListaSimple<NodoCelda> entradas =
                new ListaSimple<NodoCelda>();

            for (int fila = 1;
                 fila <= ciudad.Filas;
                 fila++)
            {
                for (int columna = 1;
                     columna <= ciudad.Columnas;
                     columna++)
                {
                    NodoCelda? celda =
                        ciudad.Obtener(
                            fila,
                            columna
                        );

                    if (celda != null &&
                        celda.EsEntrada)
                    {
                        entradas.Insertar(celda);
                    }
                }
            }

            return entradas;
        }

        // OBTENER OBJETIVOS

        public ListaSimple<NodoCelda> ObtenerObjetivos(
            MatrizCiudad ciudad,
            string tipo)
        {
            ListaSimple<NodoCelda> objetivos =
                new ListaSimple<NodoCelda>();

            for (int fila = 1;
                 fila <= ciudad.Filas;
                 fila++)
            {
                for (int columna = 1;
                     columna <= ciudad.Columnas;
                     columna++)
                {
                    NodoCelda? celda =
                        ciudad.Obtener(
                            fila,
                            columna
                        );

                    if (celda == null)
                    {
                        continue;
                    }

                    if (tipo.Equals(
                            "rescate",
                            System.StringComparison.OrdinalIgnoreCase))
                    {
                        if (celda.EsCivil)
                        {
                            objetivos.Insertar(celda);
                        }
                    }

                    if (tipo.Equals(
                            "extraccion",
                            System.StringComparison.OrdinalIgnoreCase))
                    {
                        if (celda.EsRecurso)
                        {
                            objetivos.Insertar(celda);
                        }
                    }
                }
            }

            return objetivos;
        }

        // OBTENER ROBOTS DISPONIBLES

        public ListaSimple<Robot>
            ObtenerRobotsDisponibles(
                string tipo)
        {
            ListaSimple<Robot> disponibles =
                new ListaSimple<Robot>();

            Nodo<Robot>? actual =
                robots.Primero;

            while (actual != null)
            {
                Robot robot =
                    actual.Dato;

                if (tipo.Equals(
                        "rescate",
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    if (robot is ChapinRescue)
                    {
                        disponibles.Insertar(robot);
                    }
                }

                if (tipo.Equals(
                        "extraccion",
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    if (robot is ChapinFighter)
                    {
                        disponibles.Insertar(robot);
                    }
                }

                actual =
                    actual.Siguiente;
            }

            return disponibles;
        }

        public ListaSimple<NodoCelda>
            ObtenerAdyacentesRecurso(
                NodoCelda recurso)
        {
            ListaSimple<NodoCelda> adyacentes =
                new ListaSimple<NodoCelda>();

            // ARRIBA
            if (recurso.Arriba != null)
            {
                if (!recurso.Arriba.EsIntransitable &&
                    !recurso.Arriba.EsRecurso)
                {
                    adyacentes.Insertar(
                        recurso.Arriba
                    );
                }
            }

            // DERECHA
            if (recurso.Derecha != null)
            {
                if (!recurso.Derecha.EsIntransitable &&
                    !recurso.Derecha.EsRecurso)
                {
                    adyacentes.Insertar(
                        recurso.Derecha
                    );
                }
            }

            // ABAJO
            if (recurso.Abajo != null)
            {
                if (!recurso.Abajo.EsIntransitable &&
                    !recurso.Abajo.EsRecurso)
                {
                    adyacentes.Insertar(
                        recurso.Abajo
                    );
                }
            }

            // IZQUIERDA
            if (recurso.Izquierda != null)
            {
                if (!recurso.Izquierda.EsIntransitable &&
                    !recurso.Izquierda.EsRecurso)
                {
                    adyacentes.Insertar(
                        recurso.Izquierda
                    );
                }
            }

            return adyacentes;
        }

        // EJECUTAR MISIÓN

        public ResultadoMision EjecutarMision(
            MatrizCiudad ciudad,
            Robot robot,
            NodoCelda entrada,
            NodoCelda objetivo,
            string tipo)
        {
            ResultadoMision resultado =
                new ResultadoMision();

            resultado.Ciudad =
                ciudad;

            resultado.Robot =
                robot;

            resultado.Entrada =
                entrada;

            resultado.Objetivo =
                objetivo;

            resultado.TipoMision =
                tipo;

            // CAPACIDAD INICIAL

            if (robot is ChapinFighter fighter)
            {
                resultado.CapacidadInicial =
                    fighter.Capacidad;
            }

            // BUSCAR RUTA

            BuscadorRuta buscador =
                new BuscadorRuta(ciudad);

            ListaSimple<NodoCelda>? ruta =
                buscador.Buscar(
                    entrada,
                    objetivo,
                    robot,
                    tipo
                );

            // NO EXISTE RUTA

            if (ruta == null)
            {
                resultado.Exitosa =
                    false;

                resultado.Mensaje =
                    "Misión Imposible";

                ultimaMision =
                    resultado;

                return resultado;
            }

            // RUTA ENCONTRADA

            resultado.Exitosa =
                true;

            resultado.Ruta =
                ruta;

            // CALCULAR CAPACIDAD FINAL

            Robot robotFinal =
                robot.Clonar();

            for (int i = 0;
                 i < ruta.Cantidad;
                 i++)
            {
                NodoCelda? celda =
                    ruta.ObtenerEn(i);

                if (celda != null)
                {
                    robotFinal.Ingresar(celda);
                }
            }

            if (robotFinal is ChapinFighter fighterFinal)
            {
                resultado.CapacidadFinal =
                    fighterFinal.Capacidad;
            }
            else
            {
                resultado.CapacidadFinal =
                    0;
            }

            resultado.Mensaje =
                "Misión ejecutada correctamente.";

            ultimaMision =
                resultado;

            return resultado;
        }

        // ÚLTIMA MISIÓN

        public ResultadoMision?
            ObtenerUltimaMision()
        {
            return ultimaMision;
        }

        // GENERAR REPORTE

        public void GenerarReporte(
            string carpeta)
        {
            if (ultimaMision == null)
            {
                throw new Exception(
                    "No existe una misión ejecutada."
                );
            }

            ReporteRuta reporte =
                new ReporteRuta();

            reporte.Generar(
                ultimaMision,
                carpeta
            );
        }
    }
}
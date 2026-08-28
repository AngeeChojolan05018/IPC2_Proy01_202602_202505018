using System;
using System.Drawing;
using System.Windows.Forms;
using IPC2_Proy01_202602_202505018.TDA;

namespace ChapinWarriorsGUI
{
    public partial class Form1 : Form
    {
        private SistemaControl sistema;

        public Form1()
        {
            InitializeComponent();

            sistema = new SistemaControl();

            btnCargar.Click += btnCargar_Click;
            btnDatos.Click += btnDatos_Click;
            btnRescate.Click += btnRescate_Click;
            btnExtraccion.Click += btnExtraccion_Click;
            btnReporte.Click += btnReporte_Click;
            btnSalir.Click += btnSalir_Click;

            cmbCiudad.SelectedIndexChanged += cmbCiudad_SelectedIndexChanged;
            cmbRobot.SelectedIndexChanged += cmbRobot_SelectedIndexChanged;
        }

        // MOSTRAR MATRIZ GRÁFICA

        private void MostrarMatrizGrafica(
            MatrizCiudad ciudad,
            ResultadoMision? resultado = null)
        {
            // Limpiar el cuadro blanco de la derecha
            pnlCiudad.Controls.Clear();

            // Crear la tabla dentro de pnlCiudad
            TableLayoutPanel tablaMatriz =
                new TableLayoutPanel();

            tablaMatriz.RowCount =
                ciudad.Filas;

            tablaMatriz.ColumnCount =
                ciudad.Columnas;

            tablaMatriz.Dock =
                DockStyle.Fill;

            tablaMatriz.BackColor =
                Color.White;

            tablaMatriz.CellBorderStyle =
                TableLayoutPanelCellBorderStyle.Single;

            tablaMatriz.Padding =
                new Padding(8);

            for (int columna = 0;
                 columna < ciudad.Columnas;
                 columna++)
            {
                tablaMatriz.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100f / ciudad.Columnas
                    )
                );
            }


            for (int fila = 0;
                 fila < ciudad.Filas;
                 fila++)
            {
                tablaMatriz.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        100f / ciudad.Filas
                    )
                );
            }

            // Agregar la tabla al cuadro blanco
            pnlCiudad.Controls.Add(
                tablaMatriz
            );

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

                    Label casilla =
                        CrearCasilla(
                            celda,
                            resultado
                        );

                    tablaMatriz.Controls.Add(
                        casilla,
                        columna - 1,
                        fila - 1
                    );
                }
            }

            pnlCiudad.Visible = true;
            pnlCiudad.BringToFront();
        }

       private Label CrearCasilla(
    NodoCelda? celda,
    ResultadoMision? resultado)
{
    Label casilla = new Label();

    casilla.Dock = DockStyle.Fill;
    casilla.Margin = new Padding(1);
    casilla.TextAlign = ContentAlignment.MiddleCenter;

    casilla.Font = new Font(
        "Segoe UI",
        8F,
        FontStyle.Bold
    );

    casilla.ForeColor = Color.Black;
    casilla.BackColor = Color.White;
    casilla.Text = "";

    if (celda == null)
    {
        return casilla;
    }

    bool perteneceAlCamino =
        PerteneceAlCamino(
            celda,
            resultado
        );

    // OBSTÁCULO

    if (celda.EsIntransitable)
    {
        casilla.BackColor = Color.Black;
        casilla.ForeColor = Color.White;
        casilla.Text = "■";

        return casilla;
    }

    // ENTRADA

    if (celda.EsEntrada)
    {
        casilla.BackColor = Color.LimeGreen;
        casilla.ForeColor = Color.White;
        casilla.Text = "E";

        if (perteneceAlCamino)
        {
            casilla.BorderStyle = BorderStyle.Fixed3D;
        }

        return casilla;
    }

    // MILITAR

    if (celda.TieneMilitar)
    {
        casilla.BackColor = Color.RoyalBlue;
        casilla.ForeColor = Color.White;
        casilla.Text = "M";

        if (perteneceAlCamino)
        {
            casilla.BorderStyle = BorderStyle.Fixed3D;
        }

        return casilla;
    }

    // CIVIL

    if (celda.EsCivil)
    {
        casilla.BackColor = Color.Gold;
        casilla.ForeColor = Color.Black;
        casilla.Text = "C";

        if (perteneceAlCamino)
        {
            casilla.BorderStyle = BorderStyle.Fixed3D;
        }

        return casilla;
    }

    // RECURSO

    if (celda.EsRecurso)
    {
        casilla.BackColor = Color.HotPink;
        casilla.ForeColor = Color.White;
        casilla.Text = "R";

        if (perteneceAlCamino)
        {
            casilla.BorderStyle = BorderStyle.Fixed3D;
        }

        return casilla;
    }

    //LIBRE

    if (perteneceAlCamino)
    {
        // ESTA ES LA PARTE IMPORTANTE
        // Pintamos claramente el camino.

        casilla.BackColor = Color.LightGreen;
        casilla.ForeColor = Color.DarkGreen;

        casilla.Text = "●";

        casilla.Font = new Font(
            "Segoe UI",
            10F,
            FontStyle.Bold
        );

        casilla.BorderStyle =
            BorderStyle.Fixed3D;

        return casilla;
    }

    // CELDA LIBRE NORMAL

    casilla.BackColor = Color.White;

    return casilla;
}

        //CELDA PERTENECE A LA RUTA

        private bool PerteneceAlCamino(
            NodoCelda celda,
            ResultadoMision? resultado)
        {
            if (resultado == null ||
                resultado.Ruta == null)
            {
                return false;
            }

            for (int i = 0;
                 i < resultado.Ruta.Cantidad;
                 i++)
            {
                NodoCelda? ruta =
                    resultado.Ruta.ObtenerEn(i);

                if (ruta == null)
                {
                    continue;
                }

                if (ruta.Fila == celda.Fila &&
                    ruta.Columna == celda.Columna)
                {
                    return true;
                }
            }

            return false;
        }

        // LIMPIAR MATRIZ GRÁFICA

        private void OcultarMatrizGrafica()
        {
            if (pnlCiudad != null)
            {
                pnlCiudad.Controls.Clear();
            }
        }

        // CARGAR XML

        private void btnCargar_Click(
            object? sender,
            EventArgs e)
        {
            OpenFileDialog abrirArchivo =
                new OpenFileDialog();

            abrirArchivo.Title =
                "Seleccionar archivo de configuración";

            abrirArchivo.Filter =
                "Archivos XML (*.xml)|*.xml";

            if (abrirArchivo.ShowDialog() !=
                DialogResult.OK)
            {
                return;
            }

            try
            {
                sistema =
                    new SistemaControl();

                LectorConfiguracion lector =
                    new LectorConfiguracion();

                lector.Cargar(
                    abrirArchivo.FileName,
                    sistema
                );

                OcultarMatrizGrafica();

                CargarCombos();

                txtInformacion.Clear();

                txtInformacion.AppendText(
                    "=== CONFIGURACIÓN CARGADA ===\r\n\r\n"
                );

                txtInformacion.AppendText(
                    "Archivo:\r\n" +
                    abrirArchivo.FileName +
                    "\r\n\r\n"
                );

                txtInformacion.AppendText(
                    "Ciudades cargadas: " +
                    sistema.CantidadCiudades +
                    "\r\n"
                );

                txtInformacion.AppendText(
                    "Robots cargados: " +
                    sistema.CantidadRobots +
                    "\r\n\r\n"
                );

                txtInformacion.AppendText(
                    "Seleccione ciudad, robot, entrada y objetivo.\r\n"
                );

                MessageBox.Show(
                    "Configuración cargada correctamente.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el archivo XML.\r\n\r\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CARGAR COMBOS

        private void CargarCombos()
        {
            cmbCiudad.Items.Clear();
            cmbRobot.Items.Clear();
            cmbEntrada.Items.Clear();
            cmbObjetivo.Items.Clear();

            for (int i = 0;
                 i < sistema.CantidadCiudades;
                 i++)
            {
                MatrizCiudad? ciudad =
                    sistema.ObtenerCiudad(i);

                if (ciudad != null)
                {
                    cmbCiudad.Items.Add(
                        ciudad.Nombre
                    );
                }
            }

            for (int i = 0;
                 i < sistema.CantidadRobots;
                 i++)
            {
                Robot? robot =
                    sistema.ObtenerRobot(i);

                if (robot != null)
                {
                    cmbRobot.Items.Add(
                        robot.Nombre +
                        " - " +
                        robot.Tipo
                    );
                }
            }

            if (cmbCiudad.Items.Count > 0)
            {
                cmbCiudad.SelectedIndex = 0;
            }

            if (cmbRobot.Items.Count > 0)
            {
                cmbRobot.SelectedIndex = 0;
            }
        }

        // CARGAR ENTRADAS

        private void CargarEntradas(
            MatrizCiudad ciudad)
        {
            cmbEntrada.Items.Clear();

            ListaSimple<NodoCelda> entradas =
                sistema.ObtenerEntradas(ciudad);

            for (int i = 0;
                 i < entradas.Cantidad;
                 i++)
            {
                NodoCelda? entrada =
                    entradas.ObtenerEn(i);

                if (entrada != null)
                {
                    cmbEntrada.Items.Add(
                        "Entrada (" +
                        entrada.Fila +
                        ", " +
                        entrada.Columna +
                        ")"
                    );
                }
            }

            if (cmbEntrada.Items.Count > 0)
            {
                cmbEntrada.SelectedIndex = 0;
            }
        }

        // CARGAR OBJETIVOS

        private void CargarObjetivos(
            MatrizCiudad ciudad,
            string tipoMision)
        {
            cmbObjetivo.Items.Clear();

            ListaSimple<NodoCelda> objetivos =
                sistema.ObtenerObjetivos(
                    ciudad,
                    tipoMision
                );

            for (int i = 0;
                 i < objetivos.Cantidad;
                 i++)
            {
                NodoCelda? objetivo =
                    objetivos.ObtenerEn(i);

                if (objetivo == null)
                {
                    continue;
                }

                if (tipoMision == "rescate")
                {
                    cmbObjetivo.Items.Add(
                        "Civil (" +
                        objetivo.Fila +
                        ", " +
                        objetivo.Columna +
                        ")"
                    );
                }
                else
                {
                    cmbObjetivo.Items.Add(
                        "Recurso (" +
                        objetivo.Fila +
                        ", " +
                        objetivo.Columna +
                        ")"
                    );
                }
            }

            if (cmbObjetivo.Items.Count > 0)
            {
                cmbObjetivo.SelectedIndex = 0;
            }
        }

        // CAMBIO DE CIUDAD

        private void cmbCiudad_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            cmbEntrada.Items.Clear();
            cmbObjetivo.Items.Clear();

            if (cmbCiudad.SelectedIndex < 0)
            {
                return;
            }

            MatrizCiudad? ciudad =
                sistema.ObtenerCiudad(
                    cmbCiudad.SelectedIndex
                );

            if (ciudad != null)
            {
                CargarEntradas(ciudad);

                string tipo =
                    ObtenerTipoMisionSeleccionada();

                CargarObjetivos(
                    ciudad,
                    tipo
                );
            }
        }

        // CAMBIO DE ROBOT

        private void cmbRobot_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (cmbCiudad.SelectedIndex < 0)
            {
                return;
            }

            MatrizCiudad? ciudad =
                sistema.ObtenerCiudad(
                    cmbCiudad.SelectedIndex
                );

            if (ciudad != null)
            {
                string tipo =
                    ObtenerTipoMisionSeleccionada();

                CargarObjetivos(
                    ciudad,
                    tipo
                );
            }
        }

        // DETERMINAR MISIÓN

        private string ObtenerTipoMisionSeleccionada()
        {
            if (cmbRobot.SelectedIndex >= 0)
            {
                Robot? robot =
                    sistema.ObtenerRobot(
                        cmbRobot.SelectedIndex
                    );

                if (robot is ChapinFighter)
                {
                    return "extraccion";
                }
            }

            return "rescate";
        }

        // VER DATOS

        private void btnDatos_Click(
            object? sender,
            EventArgs e)
        {
            OcultarMatrizGrafica();

            txtInformacion.Clear();

            txtInformacion.AppendText(
                sistema.ObtenerInformacion()
            );

            txtInformacion.AppendText(
                "\r\n"
            );

            if (sistema.CantidadCiudades == 0)
            {
                txtInformacion.AppendText(
                    "No hay ciudades para mostrar.\r\n"
                );

                return;
            }

            for (int indice = 0;
                 indice < sistema.CantidadCiudades;
                 indice++)
            {
                MatrizCiudad? ciudad =
                    sistema.ObtenerCiudad(indice);

                if (ciudad != null)
                {
                    MostrarMatriz(ciudad);
                }
            }
        }

        // MATRIZ DE TEXTO

        private void MostrarMatriz(
            MatrizCiudad ciudad)
        {
            txtInformacion.AppendText(
                "MATRIZ DE " +
                ciudad.Nombre.ToUpper() +
                "\r\n\r\n"
            );

            txtInformacion.AppendText(
                "     "
            );

            for (int columna = 1;
                 columna <= ciudad.Columnas;
                 columna++)
            {
                txtInformacion.AppendText(
                    columna.ToString("00") +
                    " "
                );
            }

            txtInformacion.AppendText(
                "\r\n"
            );

            txtInformacion.AppendText(
                "     "
            );

            for (int columna = 1;
                 columna <= ciudad.Columnas;
                 columna++)
            {
                txtInformacion.AppendText(
                    "---"
                );
            }

            txtInformacion.AppendText(
                "\r\n"
            );

            for (int fila = 1;
                 fila <= ciudad.Filas;
                 fila++)
            {
                txtInformacion.AppendText(
                    fila.ToString("00") +
                    " | "
                );

                for (int columna = 1;
                     columna <= ciudad.Columnas;
                     columna++)
                {
                    NodoCelda? celda =
                        ciudad.Obtener(
                            fila,
                            columna
                        );

                    char simbolo =
                        '·';

                    if (celda != null)
                    {
                        if (celda.TieneMilitar)
                            simbolo = 'M';

                        else if (celda.EsIntransitable)
                            simbolo = '█';

                        else if (celda.EsEntrada)
                            simbolo = 'E';

                        else if (celda.EsCivil)
                            simbolo = 'C';

                        else if (celda.EsRecurso)
                            simbolo = 'R';
                    }

                    txtInformacion.AppendText(
                        " " +
                        simbolo +
                        "  "
                    );
                }

                txtInformacion.AppendText(
                    "\r\n"
                );
            }

            txtInformacion.AppendText(
                "\r\nLeyenda: " +
                "E = Entrada | " +
                "C = Civil | " +
                "R = Recurso | " +
                "M = Militar | " +
                "█ = Obstáculo | " +
                "· = Libre\r\n\r\n"
            );
        }

        // RESCATE

        private void btnRescate_Click(
            object? sender,
            EventArgs e)
        {
            EjecutarMisionGUI("rescate");
        }

        // EXTRACCIÓN

        private void btnExtraccion_Click(
            object? sender,
            EventArgs e)
        {
            EjecutarMisionGUI("extraccion");
        }

        // EJECUTAR MISIÓN

        private void EjecutarMisionGUI(
            string tipoMision)
        {
            txtInformacion.Clear();

            OcultarMatrizGrafica();

            string titulo =
                tipoMision == "rescate"
                ? "MISIÓN DE RESCATE "
                : " MISIÓN DE EXTRACCIÓN ";

            txtInformacion.AppendText(
                titulo +
                "\r\n\r\n"
            );

            if (sistema.CantidadCiudades == 0)
            {
                MessageBox.Show(
                    "Primero debe cargar un archivo XML.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbCiudad.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Seleccione una ciudad.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbRobot.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Seleccione un robot.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbEntrada.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Seleccione una entrada.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbObjetivo.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Seleccione un objetivo.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MatrizCiudad? ciudad =
                sistema.ObtenerCiudad(
                    cmbCiudad.SelectedIndex
                );

            Robot? robot =
                sistema.ObtenerRobot(
                    cmbRobot.SelectedIndex
                );

            if (ciudad == null ||
                robot == null)
            {
                return;
            }

            // VALIDAR ROBOT DE RESCATE

            if (tipoMision == "rescate" &&
                !(robot is ChapinRescue))
            {
                MessageBox.Show(
                    "Para una misión de rescate debe seleccionar un ChapinRescue.",
                    "Robot incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // VALIDAR ROBOT DE EXTRACCIÓN

            if (tipoMision == "extraccion" &&
                !(robot is ChapinFighter))
            {
                MessageBox.Show(
                    "Para una misión de extracción debe seleccionar un ChapinFighter.",
                    "Robot incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // OBTENER ENTRADAS Y OBJETIVOS

            ListaSimple<NodoCelda> entradas =
                sistema.ObtenerEntradas(ciudad);

            ListaSimple<NodoCelda> objetivos =
                sistema.ObtenerObjetivos(
                    ciudad,
                    tipoMision
                );

            NodoCelda? entrada =
                entradas.ObtenerEn(
                    cmbEntrada.SelectedIndex
                );

            NodoCelda? objetivo =
                objetivos.ObtenerEn(
                    cmbObjetivo.SelectedIndex
                );

            if (entrada == null ||
                objetivo == null)
            {
                MessageBox.Show(
                    "No se pudo obtener la entrada u objetivo seleccionado.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            // MOSTRAR DATOS DE LA MISIÓN

            txtInformacion.AppendText(
                "Ciudad: " +
                ciudad.Nombre +
                "\r\n"
            );

            txtInformacion.AppendText(
                "Tamaño: " +
                ciudad.Filas +
                " x " +
                ciudad.Columnas +
                "\r\n\r\n"
            );

            txtInformacion.AppendText(
                "Robot: " +
                robot.Nombre +
                "\r\n"
            );

            txtInformacion.AppendText(
                "Tipo: " +
                robot.Tipo +
                "\r\n\r\n"
            );

            txtInformacion.AppendText(
                "Entrada seleccionada: Fila " +
                entrada.Fila +
                ", Columna " +
                entrada.Columna +
                "\r\n"
            );

            txtInformacion.AppendText(
                (tipoMision == "rescate"
                    ? "Civil seleccionado: Fila "
                    : "Recurso seleccionado: Fila ") +
                objetivo.Fila +
                ", Columna " +
                objetivo.Columna +
                "\r\n\r\n"
            );

            txtInformacion.AppendText(
                "EJECUTANDO MISIÓN...\r\n\r\n"
            );

            Application.DoEvents();

            // EJECUTAR MISIÓN

            ResultadoMision resultado =
                sistema.EjecutarMision(
                    ciudad,
                    robot,
                    entrada,
                    objetivo,
                    tipoMision
                );

            // RESULTADO

            txtInformacion.AppendText(
                "=== RESULTADO ===\r\n\r\n"
            );

            txtInformacion.AppendText(
                resultado.Mensaje +
                "\r\n\r\n"
            );

            // MISIÓN IMPOSIBLE

            if (!resultado.Exitosa)
            {
                // Mostrar la ciudad aunque no haya ruta
                MostrarMatrizGrafica(
                    ciudad,
                    null
                );

                return;
            }

            // MOSTRAR RUTA

            if (resultado.Ruta != null)
            {
                txtInformacion.AppendText(
                    "Cantidad de celdas: " +
                    resultado.Ruta.Cantidad +
                    "\r\n\r\n"
                );

                txtInformacion.AppendText(
                    "Ruta:\r\n"
                );

                for (int i = 0;
                     i < resultado.Ruta.Cantidad;
                     i++)
                {
                    NodoCelda? celda =
                        resultado.Ruta.ObtenerEn(i);

                    if (celda != null)
                    {
                        txtInformacion.AppendText(
                            "(" +
                            celda.Fila +
                            "," +
                            celda.Columna +
                            ")"
                        );

                        if (i <
                            resultado.Ruta.Cantidad - 1)
                        {
                            txtInformacion.AppendText(
                                " -> "
                            );
                        }
                    }
                }

                txtInformacion.AppendText(
                    "\r\n"
                );
            }

            // CAPACIDAD DEL CHAPINFIGHTER

            if (robot is ChapinFighter)
            {
                txtInformacion.AppendText(
                    "\r\nCapacidad inicial: " +
                    resultado.CapacidadInicial +
                    "\r\n"
                );

                txtInformacion.AppendText(
                    "Capacidad final: " +
                    resultado.CapacidadFinal +
                    "\r\n"
                );
            }

            txtInformacion.AppendText(
                "\r\nLa misión fue ejecutada correctamente."
            );

            // MOSTRAR MATRIZ GRÁFICA RECORRIDA

            MostrarMatrizGrafica(
                ciudad,
                resultado
            );
        }

        // REPORTE

        private void btnReporte_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                ResultadoMision? mision =
                    sistema.ObtenerUltimaMision();

                if (mision == null)
                {
                    MessageBox.Show(
                        "Primero debe ejecutar una misión.",
                        "Chapin Warriors",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                FolderBrowserDialog carpeta =
                    new FolderBrowserDialog();

                carpeta.Description =
                    "Seleccione la carpeta donde se generará el reporte";

                if (carpeta.ShowDialog() !=
                    DialogResult.OK)
                {
                    return;
                }

                sistema.GenerarReporte(
                    carpeta.SelectedPath
                );

                MessageBox.Show(
                    "Reporte generado correctamente.",
                    "Chapin Warriors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo generar el reporte.\r\n\r\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // SALIR

        private void btnSalir_Click(
            object? sender,
            EventArgs e)
        {
            Application.Exit();
        }
    }
}
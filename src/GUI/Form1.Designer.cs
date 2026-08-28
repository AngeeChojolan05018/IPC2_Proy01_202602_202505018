namespace ChapinWarriorsGUI
{
        partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;

        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Button btnDatos;
        private System.Windows.Forms.Button btnRescate;
        private System.Windows.Forms.Button btnExtraccion;
        private System.Windows.Forms.Button btnReporte;
        private System.Windows.Forms.Button btnSalir;

        private System.Windows.Forms.ComboBox cmbCiudad;
        private System.Windows.Forms.ComboBox cmbRobot;
        private System.Windows.Forms.ComboBox cmbEntrada;
        private System.Windows.Forms.ComboBox cmbObjetivo;

        private System.Windows.Forms.Label lblCiudad;
        private System.Windows.Forms.Label lblRobot;
        private System.Windows.Forms.Label lblEntrada;
        private System.Windows.Forms.Label lblObjetivo;

        private System.Windows.Forms.RichTextBox txtInformacion;

        // Panel donde se dibuja la ciudad
        private System.Windows.Forms.Panel pnlCiudad;

        // Leyenda
        private System.Windows.Forms.Label lblLeyenda;
        private System.Windows.Forms.Label lblEntradaLeyenda;
        private System.Windows.Forms.Label lblLibreLeyenda;
        private System.Windows.Forms.Label lblMilitarLeyenda;
        private System.Windows.Forms.Label lblCivilLeyenda;
        private System.Windows.Forms.Label lblRecursoLeyenda;
        private System.Windows.Forms.Label lblObstaculoLeyenda;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();

            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.lblSubtitulo =
                new System.Windows.Forms.Label();

            this.btnCargar =
                new System.Windows.Forms.Button();

            this.btnDatos =
                new System.Windows.Forms.Button();

            this.btnRescate =
                new System.Windows.Forms.Button();

            this.btnExtraccion =
                new System.Windows.Forms.Button();

            this.btnReporte =
                new System.Windows.Forms.Button();

            this.btnSalir =
                new System.Windows.Forms.Button();

            this.cmbCiudad =
                new System.Windows.Forms.ComboBox();

            this.cmbRobot =
                new System.Windows.Forms.ComboBox();

            this.cmbEntrada =
                new System.Windows.Forms.ComboBox();

            this.cmbObjetivo =
                new System.Windows.Forms.ComboBox();

            this.lblCiudad =
                new System.Windows.Forms.Label();

            this.lblRobot =
                new System.Windows.Forms.Label();

            this.lblEntrada =
                new System.Windows.Forms.Label();

            this.lblObjetivo =
                new System.Windows.Forms.Label();

            this.txtInformacion =
                new System.Windows.Forms.RichTextBox();

            this.pnlCiudad =
                new System.Windows.Forms.Panel();

            this.lblLeyenda =
                new System.Windows.Forms.Label();

            this.lblEntradaLeyenda =
                new System.Windows.Forms.Label();

            this.lblLibreLeyenda =
                new System.Windows.Forms.Label();

            this.lblMilitarLeyenda =
                new System.Windows.Forms.Label();

            this.lblCivilLeyenda =
                new System.Windows.Forms.Label();

            this.lblRecursoLeyenda =
                new System.Windows.Forms.Label();

            this.lblObstaculoLeyenda =
                new System.Windows.Forms.Label();

            this.SuspendLayout();

            // VENTANA

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 15F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(1450, 850);

            this.MinimumSize =
                new System.Drawing.Size(1250, 750);

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "Chapin Warriors - Sistema de Control";

            // TITULO

            this.lblTitulo.AutoSize = true;

            this.lblTitulo.Font =
                new System.Drawing.Font(
                    "Arial",
                    26F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblTitulo.Location =
                new System.Drawing.Point(535, 25);

            this.lblTitulo.Text =
                "CHAPIN WARRIORS";

            // SUBTITULO

            this.lblSubtitulo.AutoSize = true;

            this.lblSubtitulo.Font =
                new System.Drawing.Font(
                    "Arial",
                    11F
                );

            this.lblSubtitulo.Location =
                new System.Drawing.Point(615, 68);

            this.lblSubtitulo.Text =
                "SISTEMA DE CONTROL DE MISIONES";

            // PANEL IZQUIERDO


            this.btnCargar.Location =
                new System.Drawing.Point(30, 120);

            this.btnCargar.Size =
                new System.Drawing.Size(280, 45);

            this.btnCargar.Text =
                "Cargar configuración XML";

            this.btnCargar.UseVisualStyleBackColor = true;

            //  CIUDAD 

            this.lblCiudad.AutoSize = true;

            this.lblCiudad.Font =
                new System.Drawing.Font(
                    "Arial",
                    9F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblCiudad.Location =
                new System.Drawing.Point(30, 185);

            this.lblCiudad.Text =
                "Ciudad:";

            this.cmbCiudad.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbCiudad.FormattingEnabled = true;

            this.cmbCiudad.Location =
                new System.Drawing.Point(30, 205);

            this.cmbCiudad.Size =
                new System.Drawing.Size(280, 23);

            //  ROBOT 

            this.lblRobot.AutoSize = true;

            this.lblRobot.Font =
                new System.Drawing.Font(
                    "Arial",
                    9F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblRobot.Location =
                new System.Drawing.Point(30, 245);

            this.lblRobot.Text =
                "Robot:";

            this.cmbRobot.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbRobot.FormattingEnabled = true;

            this.cmbRobot.Location =
                new System.Drawing.Point(30, 265);

            this.cmbRobot.Size =
                new System.Drawing.Size(280, 23);

            //  ENTRADA 

            this.lblEntrada.AutoSize = true;

            this.lblEntrada.Font =
                new System.Drawing.Font(
                    "Arial",
                    9F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblEntrada.Location =
                new System.Drawing.Point(30, 305);

            this.lblEntrada.Text =
                "Entrada:";

            this.cmbEntrada.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbEntrada.FormattingEnabled = true;

            this.cmbEntrada.Location =
                new System.Drawing.Point(30, 325);

            this.cmbEntrada.Size =
                new System.Drawing.Size(280, 23);

            //  OBJETIVO 

            this.lblObjetivo.AutoSize = true;

            this.lblObjetivo.Font =
                new System.Drawing.Font(
                    "Arial",
                    9F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblObjetivo.Location =
                new System.Drawing.Point(30, 365);

            this.lblObjetivo.Text =
                "Objetivo:";

            this.cmbObjetivo.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbObjetivo.FormattingEnabled = true;

            this.cmbObjetivo.Location =
                new System.Drawing.Point(30, 385);

            this.cmbObjetivo.Size =
                new System.Drawing.Size(280, 23);

            // BOTONES DE MISION

            this.btnRescate.Location =
                new System.Drawing.Point(30, 440);

            this.btnRescate.Size =
                new System.Drawing.Size(280, 45);

            this.btnRescate.Text =
                "Misión de rescate";

            this.btnRescate.UseVisualStyleBackColor = true;

            //  EXTRACCION 

            this.btnExtraccion.Location =
                new System.Drawing.Point(30, 495);

            this.btnExtraccion.Size =
                new System.Drawing.Size(280, 45);

            this.btnExtraccion.Text =
                "Misión de extracción";

            this.btnExtraccion.UseVisualStyleBackColor = true;

            //  DATOS 

            this.btnDatos.Location =
                new System.Drawing.Point(30, 550);

            this.btnDatos.Size =
                new System.Drawing.Size(280, 45);

            this.btnDatos.Text =
                "Ver ciudades y robots";

            this.btnDatos.UseVisualStyleBackColor = true;

            //  REPORTE 

            this.btnReporte.Location =
                new System.Drawing.Point(30, 605);

            this.btnReporte.Size =
                new System.Drawing.Size(280, 45);

            this.btnReporte.Text =
                "Generar reporte Graphviz";

            this.btnReporte.UseVisualStyleBackColor = true;

            //  SALIR 

            this.btnSalir.Location =
                new System.Drawing.Point(30, 660);

            this.btnSalir.Size =
                new System.Drawing.Size(280, 45);

            this.btnSalir.Text =
                "Salir";

            this.btnSalir.UseVisualStyleBackColor = true;

            // PANEL DE INFORMACION
            this.txtInformacion.Location =
                new System.Drawing.Point(340, 120);

            this.txtInformacion.Size =
                new System.Drawing.Size(480, 300);

            this.txtInformacion.ReadOnly = true;

            this.txtInformacion.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtInformacion.Font =
                new System.Drawing.Font(
                    "Consolas",
                    9F
                );

            this.txtInformacion.Text =
                "BIENVENIDO A CHAPIN WARRIORS\r\n\r\n" +
                "Cargue una configuración XML para comenzar.";

            // PANEL DE CIUDAD

            this.pnlCiudad.Location =
                new System.Drawing.Point(840, 120);

            this.pnlCiudad.Size =
                new System.Drawing.Size(580, 560);

            this.pnlCiudad.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.pnlCiudad.BackColor =
                System.Drawing.Color.White;

            this.pnlCiudad.AutoScroll = true;

            // LEYENDA

            this.lblLeyenda.AutoSize = true;

            this.lblLeyenda.Font =
                new System.Drawing.Font(
                    "Arial",
                    11F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblLeyenda.Location =
                new System.Drawing.Point(340, 445);

            this.lblLeyenda.Text =
                "LEYENDA";

            //  ENTRADA 

            this.lblEntradaLeyenda.AutoSize = true;

            this.lblEntradaLeyenda.Location =
                new System.Drawing.Point(340, 475);

            this.lblEntradaLeyenda.Text =
                "■  Entrada";

            this.lblEntradaLeyenda.ForeColor =
                System.Drawing.Color.Green;

            //  LIBRE 

            this.lblLibreLeyenda.AutoSize = true;

            this.lblLibreLeyenda.Location =
                new System.Drawing.Point(340, 505);

            this.lblLibreLeyenda.Text =
                "■  Camino / Libre";

            this.lblLibreLeyenda.ForeColor =
                System.Drawing.Color.Black;

            //  MILITAR 

            this.lblMilitarLeyenda.AutoSize = true;

            this.lblMilitarLeyenda.Location =
                new System.Drawing.Point(500, 475);

            this.lblMilitarLeyenda.Text =
                "■  Militar";

            this.lblMilitarLeyenda.ForeColor =
                System.Drawing.Color.Blue;

            //  CIVIL 

            this.lblCivilLeyenda.AutoSize = true;

            this.lblCivilLeyenda.Location =
                new System.Drawing.Point(500, 505);

            this.lblCivilLeyenda.Text =
                "■  Civil";

            this.lblCivilLeyenda.ForeColor =
                System.Drawing.Color.Goldenrod;

            //  RECURSO 

            this.lblRecursoLeyenda.AutoSize = true;

            this.lblRecursoLeyenda.Location =
                new System.Drawing.Point(650, 475);

            this.lblRecursoLeyenda.Text =
                "■  Recurso";

            this.lblRecursoLeyenda.ForeColor =
                System.Drawing.Color.HotPink;

            //  OBSTACULO 

            this.lblObstaculoLeyenda.AutoSize = true;

            this.lblObstaculoLeyenda.Location =
                new System.Drawing.Point(650, 505);

            this.lblObstaculoLeyenda.Text =
                "■  Obstáculo";

            this.lblObstaculoLeyenda.ForeColor =
                System.Drawing.Color.Black;

            // AGREGAR CONTROLES

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);

            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.btnDatos);
            this.Controls.Add(this.btnRescate);
            this.Controls.Add(this.btnExtraccion);
            this.Controls.Add(this.btnReporte);
            this.Controls.Add(this.btnSalir);

            this.Controls.Add(this.lblCiudad);
            this.Controls.Add(this.lblRobot);
            this.Controls.Add(this.lblEntrada);
            this.Controls.Add(this.lblObjetivo);

            this.Controls.Add(this.cmbCiudad);
            this.Controls.Add(this.cmbRobot);
            this.Controls.Add(this.cmbEntrada);
            this.Controls.Add(this.cmbObjetivo);

            this.Controls.Add(this.txtInformacion);

            this.Controls.Add(this.pnlCiudad);

            this.Controls.Add(this.lblLeyenda);
            this.Controls.Add(this.lblEntradaLeyenda);
            this.Controls.Add(this.lblLibreLeyenda);
            this.Controls.Add(this.lblMilitarLeyenda);
            this.Controls.Add(this.lblCivilLeyenda);
            this.Controls.Add(this.lblRecursoLeyenda);
            this.Controls.Add(this.lblObstaculoLeyenda);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
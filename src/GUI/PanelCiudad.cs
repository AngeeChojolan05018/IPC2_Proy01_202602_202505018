using System.Drawing;
using System.Windows.Forms;
using IPC2_Proy01_202602_202505018.TDA;

namespace ChapinWarriorsGUI
{
    public class PanelCiudad : Panel
    {
        private MatrizCiudad? ciudad;
        private ListaSimple<NodoCelda>? ruta;

        private int tamanoCelda = 45;

        public PanelCiudad()
        {
            DoubleBuffered = true;

            AutoScroll = true;

            BackColor = Color.White;

            BorderStyle =
                BorderStyle.FixedSingle;

            ciudad = null;
            ruta = null;
        }

        // MOSTRAR CIUDAD

        public void MostrarCiudad(
            MatrizCiudad ciudad)
        {
            this.ciudad = ciudad;

            ruta = null;

            CalcularTamano();

            Invalidate();
        }

        // MOSTRAR RUTA

        public void MostrarRuta(
            ListaSimple<NodoCelda> ruta)
        {
            this.ruta = ruta;

            Invalidate();
        }

        // LIMPIAR

        public void Limpiar()
        {
            ciudad = null;
            ruta = null;

            Invalidate();
        }

        // CALCULAR TAMAÑO

        private void CalcularTamano()
        {
            if (ciudad == null)
            {
                return;
            }

            int ancho =
                ciudad.Columnas *
                tamanoCelda;

            int alto =
                ciudad.Filas *
                tamanoCelda;

            AutoScrollMinSize =
                new Size(
                    ancho + 20,
                    alto + 20
                );
        }

        // DIBUJAR

        protected override void OnPaint(
            PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.TranslateTransform(
                AutoScrollPosition.X,
                AutoScrollPosition.Y
            );

            if (ciudad == null)
            {
                DibujarMensaje(
                    g,
                    "Cargue una ciudad para visualizarla."
                );

                return;
            }

            DibujarTitulo(
                g
            );

            DibujarMatriz(
                g
            );
        }

        // TITULO

        private void DibujarTitulo(
            Graphics g)
        {
            if (ciudad == null)
            {
                return;
            }

            using Font fuente =
                new Font(
                    "Arial",
                    14,
                    FontStyle.Bold
                );

            g.DrawString(
                ciudad.Nombre,
                fuente,
                Brushes.Black,
                10,
                10
            );
        }

        // MATRIZ

        private void DibujarMatriz(
            Graphics g)
        {
            if (ciudad == null)
            {
                return;
            }

            int inicioX = 10;
            int inicioY = 45;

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

                    int x =
                        inicioX +
                        ((columna - 1) *
                        tamanoCelda);

                    int y =
                        inicioY +
                        ((fila - 1) *
                        tamanoCelda);

                    DibujarCelda(
                        g,
                        celda,
                        x,
                        y
                    );
                }
            }
        }

        // CELDA

        private void DibujarCelda(
            Graphics g,
            NodoCelda celda,
            int x,
            int y)
        {
            Rectangle rectangulo =
                new Rectangle(
                    x,
                    y,
                    tamanoCelda,
                    tamanoCelda
                );

            Brush fondo =
                ObtenerColorFondo(celda);

            g.FillRectangle(
                fondo,
                rectangulo
            );

            g.DrawRectangle(
                Pens.Gray,
                rectangulo
            );

            string texto =
                ObtenerTexto(celda);

            if (texto != "")
            {
                using Font fuente =
                    new Font(
                        "Arial",
                        14,
                        FontStyle.Bold
                    );

                SizeF tamano =
                    g.MeasureString(
                        texto,
                        fuente
                    );

                float textoX =
                    x +
                    ((tamanoCelda -
                    tamano.Width) / 2);

                float textoY =
                    y +
                    ((tamanoCelda -
                    tamano.Height) / 2);

                g.DrawString(
                    texto,
                    fuente,
                    Brushes.Black,
                    textoX,
                    textoY
                );
            }
        }

        // COLOR DE CELDA

        private Brush ObtenerColorFondo(
            NodoCelda celda)
        {
            if (EsParteDeRuta(celda))
            {
                return Brushes.Khaki;
            }

            if (celda.EsIntransitable)
            {
                return Brushes.DimGray;
            }

            if (celda.EsEntrada)
            {
                return Brushes.LightGreen;
            }

            if (celda.EsCivil)
            {
                return Brushes.LightSkyBlue;
            }

            if (celda.EsRecurso)
            {
                return Brushes.Plum;
            }

            if (celda.TieneMilitar)
            {
                return Brushes.LightCoral;
            }

            return Brushes.White;
        }

        // TEXTO DE CELDA

        private string ObtenerTexto(
            NodoCelda celda)
        {
            if (celda.EsEntrada)
            {
                return "E";
            }

            if (celda.EsCivil)
            {
                return "C";
            }

            if (celda.EsRecurso)
            {
                return "R";
            }

            if (celda.TieneMilitar)
            {
                return "M";
            }

            if (celda.EsIntransitable)
            {
                return "X";
            }

            return "";
        }

        // COMPROBAR RUTA

        private bool EsParteDeRuta(
            NodoCelda celda)
        {
            if (ruta == null)
            {
                return false;
            }

            Nodo<NodoCelda>? actual =
                ruta.Primero;

            while (actual != null)
            {
                NodoCelda otra =
                    actual.Dato;

                if (otra.Fila == celda.Fila &&
                    otra.Columna == celda.Columna)
                {
                    return true;
                }

                actual =
                    actual.Siguiente;
            }

            return false;
        }

        // MENSAJE
        private void DibujarMensaje(
            Graphics g,
            string mensaje)
        {
            using Font fuente =
                new Font(
                    "Arial",
                    12,
                    FontStyle.Regular
                );

            g.DrawString(
                mensaje,
                fuente,
                Brushes.Gray,
                20,
                20
            );
        }
    }
}
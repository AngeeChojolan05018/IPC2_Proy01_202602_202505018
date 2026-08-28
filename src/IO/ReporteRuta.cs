using System.Diagnostics;
using System.Text;
using IPC2_Proy01_202602_202505018.TDA;

namespace ChapinWarriorsGUI
{
    public class ReporteRuta
    {
        public void Generar(
            ResultadoMision resultado,
            string carpeta)
        {
            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exitosa ||
                resultado.Ruta == null)
            {
                return;
            }

            Directory.CreateDirectory(carpeta);

            string archivoDot =
                Path.Combine(
                    carpeta,
                    "ruta.dot"
                );

            string archivoPng =
                Path.Combine(
                    carpeta,
                    "ruta.png"
                );

            StringBuilder dot =
                new StringBuilder();

            dot.AppendLine("digraph Ruta {");
            dot.AppendLine("rankdir=LR;");
            dot.AppendLine("node [shape=box];");

            for (
                int i = 0;
                i < resultado.Ruta.Cantidad;
                i++)
            {
                NodoCelda? celda =
                    resultado.Ruta.ObtenerEn(i);

                if (celda == null)
                {
                    continue;
                }

                string id =
                    "N_" +
                    celda.Fila +
                    "_" +
                    celda.Columna;

                string etiqueta =
                    "Fila " +
                    celda.Fila +
                    "\\nColumna " +
                    celda.Columna;

                dot.AppendLine(
                    id +
                    " [label=\"" +
                    etiqueta +
                    "\"];"
                );
            }

            for (
                int i = 0;
                i < resultado.Ruta.Cantidad - 1;
                i++)
            {
                NodoCelda? actual =
                    resultado.Ruta.ObtenerEn(i);

                NodoCelda? siguiente =
                    resultado.Ruta.ObtenerEn(i + 1);

                if (actual == null ||
                    siguiente == null)
                {
                    continue;
                }

                string idActual =
                    "N_" +
                    actual.Fila +
                    "_" +
                    actual.Columna;

                string idSiguiente =
                    "N_" +
                    siguiente.Fila +
                    "_" +
                    siguiente.Columna;

                dot.AppendLine(
                    idActual +
                    " -> " +
                    idSiguiente +
                    ";"
                );
            }

            dot.AppendLine("}");

           
            File.WriteAllText(
                archivoDot,
                dot.ToString(),
                new UTF8Encoding(false)
            );

            GenerarPng(
                archivoDot,
                archivoPng
            );
        }

        private void GenerarPng(
            string archivoDot,
            string archivoPng)
        {
            try
            {
                ProcessStartInfo proceso =
                    new ProcessStartInfo();

                proceso.FileName = "dot";
                proceso.Arguments =
                    "-Tpng \"" +
                    archivoDot +
                    "\" -o \"" +
                    archivoPng +
                    "\"";

                proceso.UseShellExecute = false;
                proceso.CreateNoWindow = true;
                proceso.RedirectStandardError = true;
                proceso.RedirectStandardOutput = true;

                using Process? procesoDot =
                    Process.Start(proceso);

                if (procesoDot == null)
                {
                    return;
                }

                string error =
                    procesoDot
                    .StandardError
                    .ReadToEnd();

                procesoDot.WaitForExit();

                if (procesoDot.ExitCode != 0)
                {
                    throw new Exception(
                        "Graphviz no pudo generar el PNG.\r\n\r\n" +
                        error
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "No se pudo ejecutar Graphviz.\r\n" +
                    "Verifique que Graphviz esté instalado " +
                    "y que el comando 'dot' esté disponible " +
                    "en el PATH.\r\n\r\n" +
                    ex.Message
                );
            }
        }
    }
}
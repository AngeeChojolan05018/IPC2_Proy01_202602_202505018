using System.Xml;

namespace ChapinWarriorsGUI
{
    public class LectorConfiguracion
    {
        public void Cargar(
            string rutaArchivo,
            SistemaControl sistema)
        {
            XmlDocument documento =
                new XmlDocument();

            documento.Load(rutaArchivo);

            // CIUDADES

            XmlNodeList? nodosCiudades =
                documento.SelectNodes(
                    "/configuracion/listaCiudades/ciudad"
                );

            if (nodosCiudades != null)
            {
                foreach (XmlNode nodoCiudad in nodosCiudades)
                {
                    CargarCiudad(
                        nodoCiudad,
                        sistema
                    );
                }
            }

            // ROBOTS

            XmlNodeList? nodosRobots =
                documento.SelectNodes(
                    "/configuracion/robots/robot"
                );

            if (nodosRobots != null)
            {
                foreach (XmlNode nodoRobot in nodosRobots)
                {
                    CargarRobot(
                        nodoRobot,
                        sistema
                    );
                }
            }
        }

        // CARGAR CIUDAD

        private void CargarCiudad(
            XmlNode nodoCiudad,
            SistemaControl sistema)
        {
            XmlNode? nodoNombre =
                nodoCiudad.SelectSingleNode("nombre");

            if (nodoNombre == null)
            {
                return;
            }

            string nombre =
                nodoNombre.InnerText.Trim();

            int filas =
                Convert.ToInt32(
                    nodoNombre.Attributes?["filas"]?.Value
                    ?? "0"
                );

            int columnas =
                Convert.ToInt32(
                    nodoNombre.Attributes?["columnas"]?.Value
                    ?? "0"
                );

            MatrizCiudad ciudad =
                new MatrizCiudad(
                    nombre,
                    filas,
                    columnas
                );

            // CARGAR FILAS DE LA CIUDAD

            XmlNodeList? nodosFilas =
                nodoCiudad.SelectNodes("fila");

            if (nodosFilas != null)
            {
                foreach (XmlNode nodoFila in nodosFilas)
                {
                    int numeroFila =
                        Convert.ToInt32(
                            nodoFila.Attributes?["numero"]?.Value
                            ?? "0"
                        );

                    string texto =
                        nodoFila.InnerText;

                    
                    texto =
                        texto.Replace("\"", "");

                   
                    while (texto.Length < columnas)
                    {
                        texto += " ";
                    }

                    if (texto.Length > columnas)
                    {
                        texto =
                            texto.Substring(
                                0,
                                columnas
                            );
                    }

                    // CREAR CADA CELDA

                    for (int columna = 1;
                         columna <= columnas;
                         columna++)
                    {
                        char contenido =
                            texto[columna - 1];


                        if (contenido == ' ')
                        {
                            contenido = '.';
                        }

                        ciudad.Insertar(
                            numeroFila,
                            columna,
                            contenido
                        );
                    }
                }
            }

            // CARGAR UNIDADES MILITARES

            XmlNodeList? militares =
                nodoCiudad.SelectNodes(
                    "unidadMilitar"
                );

            if (militares != null)
            {
                foreach (XmlNode militar in militares)
                {
                    int fila =
                        Convert.ToInt32(
                            militar.Attributes?["fila"]?.Value
                            ?? "0"
                        );

                    int columna =
                        Convert.ToInt32(
                            militar.Attributes?["columna"]?.Value
                            ?? "0"
                        );

                    int capacidad =
                        Convert.ToInt32(
                            militar.InnerText.Trim()
                        );

                    ciudad.ColocarMilitar(
                        fila,
                        columna,
                        capacidad
                    );
                }
            }


            // AGREGAR CIUDAD AL SISTEMA


            sistema.AgregarCiudad(ciudad);
        }


        // CARGAR ROBOT

        private void CargarRobot(
            XmlNode nodoRobot,
            SistemaControl sistema)
        {
            XmlNode? nodoNombre =
                nodoRobot.SelectSingleNode("nombre");

            if (nodoNombre == null)
            {
                return;
            }

            string nombre =
                nodoNombre.InnerText.Trim();

            string tipo =
                nodoNombre.Attributes?["tipo"]?.Value
                ?? "";

            // CHAPIN RESCUE

            if (tipo.Equals(
                    "ChapinRescue",
                    StringComparison.OrdinalIgnoreCase))
            {
                sistema.AgregarRobot(
                    new ChapinRescue(nombre)
                );

                return;
            }

            // CHAPIN FIGHTER

            if (tipo.Equals(
                    "ChapinFighter",
                    StringComparison.OrdinalIgnoreCase))
            {
                int capacidad =
                    Convert.ToInt32(
                        nodoNombre.Attributes?["capacidad"]?.Value
                        ?? "0"
                    );

                sistema.AgregarRobot(
                    new ChapinFighter(
                        nombre,
                        capacidad
                    )
                );
            }
        }
    }
}
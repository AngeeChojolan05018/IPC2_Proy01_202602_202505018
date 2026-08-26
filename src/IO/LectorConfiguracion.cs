using System;
using System.Xml;

public class LectorConfiguracion
{
    public void Cargar(string rutaArchivo, SistemaControl sistema)
    {
        XmlDocument documento = new XmlDocument();
        documento.Load(rutaArchivo);

        XmlNode? listaCiudades =
            documento.SelectSingleNode("/configuracion/listaCiudades");

        if (listaCiudades != null)
        {
            foreach (XmlNode nodoCiudad in listaCiudades.SelectNodes("ciudad"))
            {
                XmlNode? nodoNombre =
                    nodoCiudad.SelectSingleNode("nombre");

                if (nodoNombre == null)
                    continue;

                string nombre = nodoNombre.InnerText.Trim();

                int filas = Convert.ToInt32(
                    nodoNombre.Attributes?["filas"]?.Value
                );

                int columnas = Convert.ToInt32(
                    nodoNombre.Attributes?["columnas"]?.Value
                );

                MatrizCiudad ciudad =
                    new MatrizCiudad(nombre, filas, columnas);

                // Cargar las filas de la ciudad
                foreach (XmlNode nodoFila in nodoCiudad.SelectNodes("fila"))
                {
                    int numeroFila = Convert.ToInt32(
                        nodoFila.Attributes?["numero"]?.Value
                    );

                    string contenido = nodoFila.InnerText;

                    for (int columna = 1;
                         columna <= columnas;
                         columna++)
                    {
                        char caracter = ' ';

                        if (columna <= contenido.Length)
                        {
                            caracter = contenido[columna - 1];
                        }

                        ciudad.Insertar(
                            numeroFila,
                            columna,
                            caracter
                        );
                    }
                }

                // Cargar unidades militares
                foreach (XmlNode nodoUnidad
                         in nodoCiudad.SelectNodes("unidadMilitar"))
                {
                    int fila = Convert.ToInt32(
                        nodoUnidad.Attributes?["fila"]?.Value
                    );

                    int columna = Convert.ToInt32(
                        nodoUnidad.Attributes?["columna"]?.Value
                    );

                    int capacidad = Convert.ToInt32(
                        nodoUnidad.InnerText.Trim()
                    );

                    ciudad.ColocarMilitar(
                        fila,
                        columna,
                        capacidad
                    );
                }

                sistema.AgregarCiudad(ciudad);
            }
        }

        // Cargar robots
        XmlNode? nodoRobots =
            documento.SelectSingleNode("/configuracion/robots");

        if (nodoRobots != null)
        {
            foreach (XmlNode nodoRobot
                     in nodoRobots.SelectNodes("robot"))
            {
                XmlNode? nodoNombre =
                    nodoRobot.SelectSingleNode("nombre");

                if (nodoNombre == null)
                    continue;

                string nombre = nodoNombre.InnerText.Trim();

                string tipo =
                    nodoNombre.Attributes?["tipo"]?.Value ?? "";

                if (tipo == "ChapinFighter")
                {
                    int capacidad = Convert.ToInt32(
                        nodoNombre.Attributes?["capacidad"]?.Value
                    );

                    sistema.AgregarRobot(
                        new ChapinFighter(nombre, capacidad)
                    );
                }
                else if (tipo == "ChapinRescue")
                {
                    sistema.AgregarRobot(
                        new ChapinRescue(nombre)
                    );
                }
            }
        }
    }
}
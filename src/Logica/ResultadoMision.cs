using IPC2_Proy01_202602_202505018.TDA;

namespace ChapinWarriorsGUI
{
    public class ResultadoMision
    {
        public bool Exitosa { get; set; }

        public string TipoMision { get; set; }

        public MatrizCiudad? Ciudad { get; set; }

        public Robot? Robot { get; set; }

        public NodoCelda? Entrada { get; set; }

        public NodoCelda? Objetivo { get; set; }

        public ListaSimple<NodoCelda>? Ruta { get; set; }

        public int CapacidadInicial { get; set; }

        public int CapacidadFinal { get; set; }

        public string Mensaje { get; set; }

        public ResultadoMision()
        {
            Exitosa = false;

            TipoMision = "";

            Ciudad = null;
            Robot = null;
            Entrada = null;
            Objetivo = null;
            Ruta = null;

            CapacidadInicial = 0;
            CapacidadFinal = 0;

            Mensaje = "";
        }
    }
}

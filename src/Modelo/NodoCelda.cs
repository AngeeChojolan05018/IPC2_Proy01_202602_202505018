namespace ChapinWarriorsGUI
{
    public class NodoCelda
    {
        private char contenido;
        private int fila;
        private int columna;
        private int capacidadMilitar;

        public NodoCelda? Arriba { get; set; }
        public NodoCelda? Abajo { get; set; }
        public NodoCelda? Izquierda { get; set; }
        public NodoCelda? Derecha { get; set; }

        public NodoCelda(
            int fila,
            int columna,
            char contenido)
        {
            this.fila = fila;
            this.columna = columna;
            this.contenido = contenido;
            this.capacidadMilitar = 0;

            Arriba = null;
            Abajo = null;
            Izquierda = null;
            Derecha = null;
        }

        public int Fila
        {
            get
            {
                return fila;
            }
        }

        public int Columna
        {
            get
            {
                return columna;
            }
        }

        public char Contenido
        {
            get
            {
                return contenido;
            }

            set
            {
                contenido = value;
            }
        }

        public int CapacidadMilitar
        {
            get
            {
                return capacidadMilitar;
            }

            set
            {
                capacidadMilitar = value;
            }
        }

        public bool EsIntransitable
        {
            get
            {
                return contenido == '*';
            }
        }

        public bool EsRecurso
        {
            get
            {
                return contenido == 'R';
            }
        }

        public bool EsCivil
        {
            get
            {
                return contenido == 'C';
            }
        }

        public bool EsEntrada
        {
            get
            {
                return contenido == 'E';
            }
        }

        public bool TieneMilitar
        {
            get
            {
                return capacidadMilitar > 0;
            }
        }
    }
}
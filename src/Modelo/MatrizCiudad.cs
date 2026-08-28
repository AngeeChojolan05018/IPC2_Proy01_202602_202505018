namespace ChapinWarriorsGUI
{
    public class MatrizCiudad
    {
        private NodoCelda? inicio;
        private int filas;
        private int columnas;
        private string nombre;

        public MatrizCiudad(
            string nombre,
            int filas,
            int columnas)
        {
            this.nombre = nombre;
            this.filas = filas;
            this.columnas = columnas;
            inicio = null;
        }

        public string Nombre
        {
            get
            {
                return nombre;
            }
        }

        public int Filas
        {
            get
            {
                return filas;
            }
        }

        public int Columnas
        {
            get
            {
                return columnas;
            }
        }

        public NodoCelda? Inicio
        {
            get
            {
                return inicio;
            }
        }

        public void Insertar(
            int fila,
            int columna,
            char contenido)
        {
            NodoCelda nuevo =
                new NodoCelda(
                    fila,
                    columna,
                    contenido
                );

            if (inicio == null)
            {
                inicio = nuevo;
                return;
            }

            NodoCelda? izquierda =
                Obtener(fila, columna - 1);

            if (izquierda != null)
            {
                izquierda.Derecha = nuevo;
                nuevo.Izquierda = izquierda;
            }

            NodoCelda? arriba =
                Obtener(fila - 1, columna);

            if (arriba != null)
            {
                arriba.Abajo = nuevo;
                nuevo.Arriba = arriba;
            }
        }

        public NodoCelda? Obtener(
            int fila,
            int columna)
        {
            if (fila < 1 ||
                fila > filas ||
                columna < 1 ||
                columna > columnas)
            {
                return null;
            }

            NodoCelda? actual = inicio;

            for (int f = 1;
                 f < fila && actual != null;
                 f++)
            {
                actual = actual.Abajo;
            }

            for (int c = 1;
                 c < columna && actual != null;
                 c++)
            {
                actual = actual.Derecha;
            }

            return actual;
        }

        public void ColocarMilitar(
            int fila,
            int columna,
            int capacidad)
        {
            NodoCelda? celda =
                Obtener(fila, columna);

            if (celda != null)
            {
                celda.CapacidadMilitar = capacidad;
            }
        }
    }
}
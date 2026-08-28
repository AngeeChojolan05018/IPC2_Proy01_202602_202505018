using IPC2_Proy01_202602_202505018.TDA;

namespace ChapinWarriorsGUI
{
    public class BuscadorRuta
    {
        private MatrizCiudad ciudad;

        private Pila<NodoCelda> camino;

        public BuscadorRuta(
            MatrizCiudad ciudad)
        {
            this.ciudad =
                ciudad;

            camino =
                new Pila<NodoCelda>();
        }

        // BUSCAR RUTA

        public ListaSimple<NodoCelda>? Buscar(
            NodoCelda entrada,
            NodoCelda objetivo,
            Robot robot,
            string tipoMision)
        {
            camino =
                new Pila<NodoCelda>();

            bool encontrado =
                Explorar(
                    entrada,
                    objetivo,
                    robot,
                    tipoMision
                );

            if (encontrado)
            {
                return ConvertirCamino();
            }

            return null;
        }

        // EXPLORAR RUTA

        private bool Explorar(
            NodoCelda? actual,
            NodoCelda objetivo,
            Robot robot,
            string tipoMision)
        {
            if (actual == null)
            {
                return false;
            }


            // EVITAR CICLOS


            if (camino.Contiene(actual))
            {
                return false;
            }

            // EXTRACCIÓN

            bool esObjetivo = false;

            if (tipoMision.Equals(
                    "extraccion",
                    System.StringComparison.OrdinalIgnoreCase))
            {
                esObjetivo =
                    EsAdyacente(
                        actual,
                        objetivo
                    );
            }

            // El robot debe llegar a la celda del civil.

            if (tipoMision.Equals(
                    "rescate",
                    System.StringComparison.OrdinalIgnoreCase))
            {
                esObjetivo =
                    actual.Fila ==
                    objetivo.Fila
                    &&
                    actual.Columna ==
                    objetivo.Columna;
            }

            // EN EXTRACCIÓN NO SE PUEDE ENTRAR A LA CELDA DEL RECURSO

            if (tipoMision.Equals(
                    "extraccion",
                    System.StringComparison.OrdinalIgnoreCase))
            {
                if (actual.EsRecurso)
                {
                    return false;
                }
            }

            // COMPROBAR SI EL ROBOT PUEDE TRANSITAR POR LA CELDA

            if (!robot.PuedeTransitar(actual))
            {
                return false;
            }

            // AGREGAR CELDA AL CAMINO

            camino.Apilar(actual);

            // SI ES EL OBJETIVO

            if (esObjetivo)
            {
                return true;
            }

            // CREAR COPIA DEL ROBOT

            Robot robotSiguiente =
                robot.Clonar();

            // EL ROBOT INGRESA A LA CELDA descuenta la capacidad del militar cuando corresponde.


            robotSiguiente.Ingresar(actual);

            // ARRIBA

            if (Explorar(
                    actual.Arriba,
                    objetivo,
                    robotSiguiente,
                    tipoMision))
            {
                return true;
            }

            // DERECHA

            if (Explorar(
                    actual.Derecha,
                    objetivo,
                    robotSiguiente,
                    tipoMision))
            {
                return true;
            }

            // ABAJO

            if (Explorar(
                    actual.Abajo,
                    objetivo,
                    robotSiguiente,
                    tipoMision))
            {
                return true;
            }

            // IZQUIERDA
            if (Explorar(
                    actual.Izquierda,
                    objetivo,
                    robotSiguiente,
                    tipoMision))
            {
                return true;
            }


            // NO ENCONTRÓ CAMINO Y PRUEBA

            camino.Desapilar();

            return false;
        }


        private bool EsAdyacente(
            NodoCelda actual,
            NodoCelda objetivo)
        {
            int diferenciaFila =
                System.Math.Abs(
                    actual.Fila -
                    objetivo.Fila
                );

            int diferenciaColumna =
                System.Math.Abs(
                    actual.Columna -
                    objetivo.Columna
                );

            return
                (diferenciaFila == 1 &&
                 diferenciaColumna == 0)
                ||
                (diferenciaFila == 0 &&
                 diferenciaColumna == 1);
        }

        // CONVERTIR PILA EN LISTA

        private ListaSimple<NodoCelda>
            ConvertirCamino()
        {
            Pila<NodoCelda> temporal =
                new Pila<NodoCelda>();

            //  CAMINO

            while (!camino.EstaVacia)
            {
                NodoCelda? celda =
                    camino.Desapilar();

                if (celda != null)
                {
                    temporal.Apilar(celda);
                }
            }

            // CREAR LISTA EN ORDEN CORRECTO

            ListaSimple<NodoCelda> ruta =
                new ListaSimple<NodoCelda>();

            while (!temporal.EstaVacia)
            {
                NodoCelda? celda =
                    temporal.Desapilar();

                if (celda != null)
                {
                    ruta.Insertar(celda);
                }
            }

            return ruta;
        }
    }
}
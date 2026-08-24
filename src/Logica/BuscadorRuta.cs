using IPC2_Proy01_202602_202505018.TDA;
public class BuscadorRuta
{
    private MatrizCiudad ciudad;
    private Pila<NodoCelda> camino = new Pila<NodoCelda>();
    private ListaSimple<NodoCelda> visitado = new ListaSimple<NodoCelda>();

    public BuscadorRuta(MatrizCiudad ciudad)
    {
        this.ciudad = ciudad;
    }

    public ListaSimple<NodoCelda> Buscar(
        NodoCelda entrada,
        NodoCelda objetivo,
        Robot robot)
    {
        if (Explorar(entrada, objetivo, robot))
        {
            return Reconstruir();
        }

        return null;
    }

    private bool Explorar(
        NodoCelda actual,
        NodoCelda objetivo,
        Robot robot)
    {
        if (actual == null)
        {
            return false;
        }

        if (EstaVisitado(actual))
        {
            return false;
        }

        // El recurso es el objetivo.
        // Se permite llegar a él aunque sea un recurso.
        bool esObjetivo =
            actual.Fila == objetivo.Fila &&
            actual.Columna == objetivo.Columna;

        if (!esObjetivo && !robot.PuedeTransitar(actual))
        {
            return false;
        }

        // Marca la celda como visitada.
        visitado.Insertar(actual);

        //copia del robot para este camino.
        Robot estado = robot.Clonar();

        // entrar a la celda.
        estado.Ingresar(actual);

        // Guarda la celda en el camino actual.
        camino.Apilar(actual);

        // Llegamos al objetivo.
        if (esObjetivo)
        {
            return true;
        }

        // Intentar ir hacia arriba.
        if (Explorar(actual.Arriba, objetivo, estado))
        {
            return true;
        }

        // Intentar ir hacia la derecha.
        if (Explorar(actual.Derecha, objetivo, estado))
        {
            return true;
        }

        // Intentar ir hacia abajo.
        if (Explorar(actual.Abajo, objetivo, estado))
        {
            return true;
        }

        // Intentar ir hacia la izquierda.
        if (Explorar(actual.Izquierda, objetivo, estado))
        {
            return true;
        }

        // No se encontró camino desde esta celda.
        camino.Desapilar();
        visitado.Eliminar(actual);

        return false;
    }

    private bool EstaVisitado(NodoCelda celda)
    {
        Nodo<NodoCelda> actual = visitado.Primero;

        while (actual != null)
        {
            if (actual.Dato == celda)
            {
                return true;
            }

            actual = actual.Siguiente;
        }

        return false;
    }

    private ListaSimple<NodoCelda> Reconstruir()
    {
        Pila<NodoCelda> invertida = new Pila<NodoCelda>();

        while (!camino.EstaVacia)
        {
            invertida.Apilar(camino.Desapilar());
        }

        ListaSimple<NodoCelda> ruta = new ListaSimple<NodoCelda>();

        while (!invertida.EstaVacia)
        {
            ruta.Insertar(invertida.Desapilar());
        }

        return ruta;
    }
}
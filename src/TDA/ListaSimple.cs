namespace IPC2_Proy01_202602_202505018.TDA
{
    public class ListaSimple<T>
    {
        private Nodo<T>? primero;
        private int cantidad;

        public int Cantidad
        {
            get
            {
                return cantidad;
            }
        }

        public Nodo<T>? Primero
        {
            get
            {
                return primero;
            }
        }

        public void Insertar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo<T> actual = primero;

                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }

                actual.Siguiente = nuevo;
            }

            cantidad++;
        }

        public T? ObtenerEn(int indice)
        {
            if (indice < 0)
            {
                return default;
            }

            Nodo<T>? actual = primero;

            for (int i = 0; i < indice && actual != null; i++)
            {
                actual = actual.Siguiente;
            }

            if (actual == null)
            {
                return default;
            }

            return actual.Dato;
        }

        public bool Eliminar(T dato)
        {
            if (primero == null)
            {
                return false;
            }

            if (object.Equals(primero.Dato, dato))
            {
                primero = primero.Siguiente;
                cantidad--;

                return true;
            }

            Nodo<T> actual = primero;

            while (actual.Siguiente != null)
            {
                Nodo<T> siguiente = actual.Siguiente;

                if (object.Equals(siguiente.Dato, dato))
                {
                    actual.Siguiente = siguiente.Siguiente;
                    cantidad--;

                    return true;
                }

                actual = siguiente;
            }

            return false;
        }
    }
}
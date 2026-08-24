namespace IPC2_Proy01_202602_202505018.TDA
{
    public class ListaSimple<T>
    {
        private Nodo<T>? primero;
        private int cantidad;

        public int Cantidad
        {
            get { return cantidad; }
        }

        public Nodo<T>? Primero
        {
            get { return primero; }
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

            if (primero.Dato.Equals(dato))
            {
                primero = primero.Siguiente;
                cantidad--;
                return true;
            }

            Nodo<T> actual = primero;

            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Dato.Equals(dato))
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    cantidad--;
                    return true;
                }

                actual = actual.Siguiente;
            }

            return false;
        }
    }
}
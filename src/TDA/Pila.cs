namespace IPC2_Proy01_202602_202505018.TDA
{
    public class Pila<T>
    {
        private Nodo<T>? tope;
        private int cantidad;

        public int Cantidad
        {
            get
            {
                return cantidad;
            }
        }

        public bool EstaVacia
        {
            get
            {
                return tope == null;
            }
        }

        public void Apilar(T dato)
        {
            Nodo<T> nuevo =
                new Nodo<T>(dato);

            nuevo.Siguiente = tope;
            tope = nuevo;

            cantidad++;
        }

        public T? Desapilar()
        {
            if (tope == null)
            {
                return default;
            }

            T dato =
                tope.Dato;

            tope =
                tope.Siguiente;

            cantidad--;

            return dato;
        }

        // COMPROBAR SI EL DATO ESTÁ EN LA PILA

        public bool Contiene(T dato)
        {
            Nodo<T>? actual =
                tope;

            while (actual != null)
            {
                if (object.Equals(
                        actual.Dato,
                        dato))
                {
                    return true;
                }

                actual =
                    actual.Siguiente;
            }

            return false;
        }
    }
}
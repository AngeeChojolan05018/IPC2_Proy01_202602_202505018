namespace IPC2_Proy01_202602_202505018.TDA
{
    public class Cola<T>
    {
        private Nodo<T>? frente;
        private Nodo<T>? final;

        public bool EstaVacia
        {
            get
            {
                return frente == null;
            }
        }

        public void Encolar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);

            if (final == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.Siguiente = nuevo;
                final = nuevo;
            }
        }

        public T? Desencolar()
        {
            if (frente == null)
            {
                return default;
            }

            T dato = frente.Dato;

            frente = frente.Siguiente;

            if (frente == null)
            {
                final = null;
            }

            return dato;
        }
    }
}
namespace IPC2_Proy01_202602_202505018.TDA
{
    public class Nodo<T>
    {
        private T dato;

        public Nodo<T>? Siguiente;

        public Nodo(T dato)
        {
            this.dato = dato;
            Siguiente = null;
        }

        public T Dato
        {
            get
            {
                return dato;
            }

            set
            {
                dato = value;
            }
        }
    }
}
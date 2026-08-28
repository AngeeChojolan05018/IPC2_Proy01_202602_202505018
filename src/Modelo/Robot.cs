namespace ChapinWarriorsGUI
{
    public abstract class Robot
    {
        private string nombre;
        private string tipo;

        protected Robot(
            string nombre,
            string tipo)
        {
            this.nombre = nombre;
            this.tipo = tipo;
        }

        public string Nombre
        {
            get
            {
                return nombre;
            }
        }

        public string Tipo
        {
            get
            {
                return tipo;
            }
        }

        public abstract bool PuedeTransitar(
            NodoCelda celda
        );

        public abstract void Ingresar(
            NodoCelda celda
        );

        public abstract Robot Clonar();
    }
}
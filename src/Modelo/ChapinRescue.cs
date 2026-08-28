namespace ChapinWarriorsGUI
{
    public class ChapinRescue : Robot
    {
        public ChapinRescue(
            string nombre)
            : base(nombre, "ChapinRescue")
        {
        }

        public override bool PuedeTransitar(
            NodoCelda celda)
        {
            if (celda == null)
            {
                return false;
            }

            if (celda.EsIntransitable)
            {
                return false;
            }

            if (celda.EsRecurso)
            {
                return false;
            }

            if (celda.TieneMilitar)
            {
                return false;
            }

            return true;
        }

        public override void Ingresar(
            NodoCelda celda)
        {
            // ChapinRescue no pierde capacidad.
        }

        public override Robot Clonar()
        {
            return new ChapinRescue(Nombre);
        }
    }
}
public abstract class Robot
{
    private string nombre;
    private string tipo;

    protected Robot(string nombre, string tipo)
    {
        this.nombre = nombre;
        this.tipo = tipo;
    }

    public string Nombre
    {
        get { return nombre; }
    }

    public string Tipo
    {
        get { return tipo; }
    }

    // Determina si el robot puede pasar por una celda.
    public abstract bool PuedeTransitar(NodoCelda celda);

    // Define qué ocurre cuando el robot entra a una celda.
    public abstract void Ingresar(NodoCelda celda);

    public abstract Robot Clonar();
}


// Robot de rescate
public class ChapinRescue : Robot
{
    public ChapinRescue(string nombre)
        : base(nombre, "ChapinRescue")
    {
    }

    public override bool PuedeTransitar(NodoCelda celda)
    {
        if (celda == null || celda.EsIntransitable)
            return false;

        if (celda.EsRecurso)
            return false;

        return !celda.TieneMilitar;
    }

   
    public override void Ingresar(NodoCelda celda)
    {
    }

    public override Robot Clonar()
    {
        return new ChapinRescue(Nombre);
    }
}


// Robot de combate
public class ChapinFighter : Robot
{
    private int capacidad;

    public ChapinFighter(string nombre, int capacidad)
        : base(nombre, "ChapinFighter")
    {
        this.capacidad = capacidad;
    }

    public int Capacidad
    {
        get { return capacidad; }
        set { capacidad = value; }
    }

    //enfrentarse a un militar únicamente si su capacidad es mayor.
    public override bool PuedeTransitar(NodoCelda celda)
    {
        if (celda == null || celda.EsIntransitable)
            return false;

        if (celda.TieneMilitar)
            return capacidad > celda.CapacidadMilitar;

        return true;
    }

    // Al derrotar a un militar pierde esa capacidad.
    public override void Ingresar(NodoCelda celda)
    {
        if (celda.TieneMilitar)
        {
            capacidad -= celda.CapacidadMilitar;
        }
    }

    public override Robot Clonar()
    {
        return new ChapinFighter(Nombre, capacidad);
    }
}
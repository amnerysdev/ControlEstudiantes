namespace ControlEstudiantes.Modelos;

/// <summary>Calificación obtenida en una actividad. La nota va de 0 a 100.</summary>
public abstract class Evaluacion
{
    public string Titulo { get; }
    public double Nota { get; }
    public abstract string Tipo { get; }

    protected Evaluacion(string titulo, double nota)
    {
        Titulo = titulo.Trim();
        Nota = nota;
    }
}

public class Examen : Evaluacion
{
    public Examen(string titulo, double nota) : base(titulo, nota) { }
    public override string Tipo => "Examen";
}

public class Practica : Evaluacion
{
    public Practica(string titulo, double nota) : base(titulo, nota) { }
    public override string Tipo => "Práctica";
}

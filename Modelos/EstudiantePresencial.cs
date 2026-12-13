namespace ControlEstudiantes.Modelos;

/// <summary>Estudiante presencial: exámenes 60 %, prácticas 40 %.</summary>
public class EstudiantePresencial : Estudiante
{
    public string Aula { get; }

    public EstudiantePresencial(string matricula, string nombre, string aula) : base(matricula, nombre)
        => Aula = aula.Trim();

    public override string Modalidad => "Presencial";
    protected override double PesoExamenes => 0.60;

    public override string MostrarDatos() => $"{base.MostrarDatos()} - Aula: {Aula}";
}

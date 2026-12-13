namespace ControlEstudiantes.Modelos;

/// <summary>Estudiante a distancia: exámenes 40 %, prácticas 60 %.</summary>
public class EstudianteDistancia : Estudiante
{
    public string Correo { get; }

    public EstudianteDistancia(string matricula, string nombre, string correo) : base(matricula, nombre)
        => Correo = correo.Trim();

    public override string Modalidad => "A distancia";
    protected override double PesoExamenes => 0.40;

    public override string MostrarDatos() => $"{base.MostrarDatos()} - Correo: {Correo}";
}

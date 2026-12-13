namespace ControlEstudiantes.Modelos;

/// <summary>Docente dueño del control: imparte una o más asignaturas.</summary>
public class Docente : Persona
{
    private Asignatura[] _asignaturas = Array.Empty<Asignatura>();

    public Docente(string codigo, string nombre) : base(codigo, nombre) { }

    public Asignatura[] Asignaturas => (Asignatura[])_asignaturas.Clone();

    public Asignatura BuscarAsignatura(string codigo) => _asignaturas.FirstOrDefault(a =>
        a.Codigo.Equals(codigo.Trim(), StringComparison.OrdinalIgnoreCase));

    public OperationResult AgregarAsignatura(string codigo, string nombre)
    {
        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
            return OperationResult.Error("El código y el nombre son obligatorios.");
        if (BuscarAsignatura(codigo) != null)
            return OperationResult.Error("Ya existe una asignatura con ese código.");

        var asignatura = new Asignatura(codigo, nombre);
        Array.Resize(ref _asignaturas, _asignaturas.Length + 1);
        _asignaturas[^1] = asignatura;
        return OperationResult.Ok($"Asignatura {asignatura.Codigo} - {asignatura.Nombre} creada.", asignatura);
    }

    public override string MostrarDatos() => $"Docente: {base.MostrarDatos()}";
}

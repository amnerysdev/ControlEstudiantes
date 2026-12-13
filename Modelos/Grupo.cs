namespace ControlEstudiantes.Modelos;

/// <summary>Grupo (sección) de una asignatura.</summary>
public class Grupo
{
    private Estudiante[] _estudiantes = Array.Empty<Estudiante>();

    public string Codigo { get; }

    public Grupo(string codigo) => Codigo = codigo.Trim().ToUpperInvariant();

    // Se entrega una copia para que el arreglo interno no se modifique desde fuera.
    public Estudiante[] Estudiantes => (Estudiante[])_estudiantes.Clone();

    public Estudiante Buscar(string matricula) => _estudiantes.FirstOrDefault(e =>
        e.Identificacion.Equals(matricula.Trim(), StringComparison.OrdinalIgnoreCase));

    // "internal": la inscripción se hace desde Asignatura, que valida duplicados.
    internal void Agregar(Estudiante estudiante)
    {
        Array.Resize(ref _estudiantes, _estudiantes.Length + 1);
        _estudiantes[^1] = estudiante;
    }

    /// <summary>
    /// Porcentaje de aprobados sobre el total de inscritos.
    /// Quien no tiene notas todavía cuenta como no aprobado.
    /// </summary>
    public OperationResult CalcularPorcentajeAprobados()
    {
        if (_estudiantes.Length == 0)
            return OperationResult.Error("El grupo no tiene estudiantes.");

        int aprobados = _estudiantes.Count(e => e.Aprobado);
        double porcentaje = aprobados * 100.0 / _estudiantes.Length;
        return OperationResult.Ok(
            $"Aprobados: {aprobados} de {_estudiantes.Length} ({porcentaje:F2} %)", porcentaje);
    }
}

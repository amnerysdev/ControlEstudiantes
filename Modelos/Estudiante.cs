namespace ControlEstudiantes.Modelos;

/// <summary>
/// Estudiante genérico. Es abstracto: siempre se crea un presencial o uno a distancia.
/// Cada tipo define cuánto pesan exámenes y prácticas (polimorfismo).
/// </summary>
public abstract class Estudiante : Persona
{
    public const double NotaMinima = 70;

    // Las calificaciones se guardan en un arreglo privado.
    private Evaluacion[] _evaluaciones = Array.Empty<Evaluacion>();

    protected Estudiante(string matricula, string nombre) : base(matricula, nombre) { }

    public abstract string Modalidad { get; }
    protected abstract double PesoExamenes { get; }
    protected double PesoPracticas => 1 - PesoExamenes;

    public OperationResult RegistrarEvaluacion(Evaluacion evaluacion)
    {
        if (string.IsNullOrWhiteSpace(evaluacion.Titulo))
            return OperationResult.Error("El título de la evaluación es obligatorio.");

        // La condición negada también rechaza valores no numéricos (NaN).
        if (!(evaluacion.Nota >= 0 && evaluacion.Nota <= 100))
            return OperationResult.Error("La nota debe estar entre 0 y 100.");

        bool repetida = _evaluaciones.Any(e => e.Tipo == evaluacion.Tipo &&
            e.Titulo.Equals(evaluacion.Titulo, StringComparison.OrdinalIgnoreCase));
        if (repetida)
            return OperationResult.Error($"{Nombre} ya tiene nota en {evaluacion.Tipo} '{evaluacion.Titulo}'.");

        Array.Resize(ref _evaluaciones, _evaluaciones.Length + 1);
        _evaluaciones[^1] = evaluacion;
        return OperationResult.Ok($"Nota de {evaluacion.Tipo.ToLower()} registrada para {Nombre}.", evaluacion);
    }

    /// <summary>Promedio de un tipo de evaluación, o null si no hay notas de ese tipo.</summary>
    private double? Promedio<T>() where T : Evaluacion
    {
        T[] notas = _evaluaciones.OfType<T>().ToArray();
        return notas.Length == 0 ? null : notas.Average(e => e.Nota);
    }

    public double? PromedioExamenes => Promedio<Examen>();
    public double? PromedioPracticas => Promedio<Practica>();

    /// <summary>
    /// Nota final ponderada según la modalidad. Si todavía falta un tipo de
    /// evaluación, se usa el promedio del tipo registrado (nota provisional).
    /// </summary>
    public virtual double? CalcularNotaFinal()
    {
        double? ex = PromedioExamenes, pr = PromedioPracticas;
        double? final = (ex.HasValue && pr.HasValue)
            ? ex * PesoExamenes + pr * PesoPracticas
            : ex ?? pr;
        return final.HasValue ? Math.Round(final.Value, 2, MidpointRounding.AwayFromZero) : null;
    }

    public bool EsProvisional => PromedioExamenes.HasValue != PromedioPracticas.HasValue;

    public bool Aprobado => CalcularNotaFinal() >= NotaMinima;

    public override string MostrarDatos() => $"{base.MostrarDatos()} ({Modalidad})";
}

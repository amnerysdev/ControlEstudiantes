namespace ControlEstudiantes.Modelos;

/// <summary>Asignatura que imparte el docente; puede tener varios grupos.</summary>
public class Asignatura
{
    private Grupo[] _grupos = Array.Empty<Grupo>();

    public string Codigo { get; }
    public string Nombre { get; }

    public Asignatura(string codigo, string nombre)
    {
        Codigo = codigo.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
    }

    public Grupo[] Grupos => (Grupo[])_grupos.Clone();

    public Grupo BuscarGrupo(string codigo) => _grupos.FirstOrDefault(g =>
        g.Codigo.Equals(codigo.Trim(), StringComparison.OrdinalIgnoreCase));

    public OperationResult AgregarGrupo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return OperationResult.Error("El código del grupo es obligatorio.");
        if (BuscarGrupo(codigo) != null)
            return OperationResult.Error("Ya existe un grupo con ese código en la asignatura.");

        var grupo = new Grupo(codigo);
        Array.Resize(ref _grupos, _grupos.Length + 1);
        _grupos[^1] = grupo;
        return OperationResult.Ok($"Grupo {grupo.Codigo} creado en {Nombre}.", grupo);
    }

    /// <summary>Inscribe a un estudiante; no puede estar en dos grupos de la misma asignatura.</summary>
    public OperationResult Inscribir(string codigoGrupo, Estudiante estudiante)
    {
        Grupo grupo = BuscarGrupo(codigoGrupo);
        if (grupo == null)
            return OperationResult.Error("El grupo no existe.");
        if (string.IsNullOrWhiteSpace(estudiante.Identificacion) || string.IsNullOrWhiteSpace(estudiante.Nombre))
            return OperationResult.Error("La matrícula y el nombre son obligatorios.");

        Grupo actual = _grupos.FirstOrDefault(g => g.Buscar(estudiante.Identificacion) != null);
        if (actual != null)
            return OperationResult.Error(
                $"La matrícula {estudiante.Identificacion} ya está en el grupo {actual.Codigo}.");

        grupo.Agregar(estudiante);
        return OperationResult.Ok($"Agregado: {estudiante.MostrarDatos()}", estudiante);
    }
}

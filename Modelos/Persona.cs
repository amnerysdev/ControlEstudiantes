namespace ControlEstudiantes.Modelos;

/// <summary>Clase base abstracta con los datos comunes de cualquier persona.</summary>
public abstract class Persona
{
    // Solo lectura desde fuera (encapsulamiento).
    public string Identificacion { get; }
    public string Nombre { get; }

    protected Persona(string identificacion, string nombre)
    {
        Identificacion = identificacion.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
    }

    /// <summary>Cada clase derivada puede sobrescribir cómo se presenta.</summary>
    public virtual string MostrarDatos() => $"{Identificacion} - {Nombre}";
}

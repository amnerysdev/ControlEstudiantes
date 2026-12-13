namespace ControlEstudiantes.Modelos;

/// <summary>
/// Modelo de respuesta único para las operaciones del sistema.
/// En lugar de lanzar excepciones ante errores esperados (dato repetido,
/// nota fuera de rango, etc.), cada operación devuelve uno de estos objetos.
/// Los nombres de las propiedades siguen los pedidos en el enunciado.
/// </summary>
public class OperationResult
{
    public string message { get; private set; }
    public bool success { get; private set; }
    public dynamic data { get; private set; }

    // Constructor privado: los resultados solo se crean con Ok() o Error().
    private OperationResult(bool success, string message, object data)
    {
        this.success = success;
        this.message = message;
        this.data = data;
    }

    public static OperationResult Ok(string message, object data = null) => new(true, message, data);

    public static OperationResult Error(string message) => new(false, message, null);
}

using System.Globalization;
using ControlEstudiantes.Modelos;

namespace ControlEstudiantes.UI;

/// <summary>Funciones reutilizables para leer del teclado y mostrar resultados.</summary>
public static class Consola
{
    public static string Leer(string etiqueta)
    {
        Console.Write($"{etiqueta}: ");
        string linea = Console.ReadLine();
        if (linea == null) Environment.Exit(0); // fin de la entrada
        return linea.Trim();
    }

    /// <summary>Repite la pregunta hasta recibir un texto no vacío.</summary>
    public static string LeerObligatorio(string etiqueta)
    {
        while (true)
        {
            string texto = Leer(etiqueta);
            if (texto.Length > 0) return texto;
            Mostrar(OperationResult.Error("Este dato es obligatorio."));
        }
    }

    /// <summary>Convierte el texto a una nota; admite punto o coma decimal.</summary>
    public static OperationResult ConvertirNota(string texto)
    {
        bool valido = double.TryParse(texto.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double nota);
        return valido && nota >= 0 && nota <= 100
            ? OperationResult.Ok("Nota válida.", nota)
            : OperationResult.Error("Escriba un número entre 0 y 100.");
    }

    public static void Mostrar(OperationResult resultado)
    {
        Console.ForegroundColor = resultado.success ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"  [{(resultado.success ? "OK" : "ERROR")}] {resultado.message}");
        Console.ResetColor();
    }

    public static void Titulo(string texto)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n=== {texto} ===");
        Console.ResetColor();
    }
}

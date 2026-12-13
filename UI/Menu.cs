using ControlEstudiantes.Modelos;

namespace ControlEstudiantes.UI;

/// <summary>Menú principal: pide datos y delega el trabajo en los modelos.</summary>
public class Menu
{
    private readonly Docente _docente;

    public Menu(Docente docente) => _docente = docente;

    public void Ejecutar()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine(_docente.MostrarDatos());
            Console.WriteLine("1. Crear asignatura");
            Console.WriteLine("2. Crear grupo");
            Console.WriteLine("3. Agregar estudiantes a un grupo");
            Console.WriteLine("4. Registrar calificaciones");
            Console.WriteLine("5. Listado de calificaciones por grupo");
            Console.WriteLine("6. Porcentaje de aprobados por grupo");
            Console.WriteLine("0. Salir");

            switch (Consola.Leer("Opción"))
            {
                case "1": CrearAsignatura(); break;
                case "2": CrearGrupo(); break;
                case "3": AgregarEstudiantes(); break;
                case "4": RegistrarCalificaciones(); break;
                case "5": ListarCalificaciones(); break;
                case "6": MostrarPorcentajes(); break;
                case "0": return;
                default: Consola.Mostrar(OperationResult.Error("Opción no válida.")); break;
            }
        }
    }

    private void CrearAsignatura()
    {
        Consola.Titulo("Crear asignatura");
        string codigo = Consola.Leer("Código");
        string nombre = Consola.Leer("Nombre");
        Consola.Mostrar(_docente.AgregarAsignatura(codigo, nombre));
    }

    private Asignatura PedirAsignatura()
    {
        if (_docente.Asignaturas.Length == 0)
        {
            Consola.Mostrar(OperationResult.Error("Primero cree una asignatura (opción 1)."));
            return null;
        }
        Console.WriteLine("Asignaturas: " +
            string.Join(", ", _docente.Asignaturas.Select(a => $"{a.Codigo} ({a.Nombre})")));
        Asignatura asignatura = _docente.BuscarAsignatura(Consola.Leer("Código de asignatura"));
        if (asignatura == null)
            Consola.Mostrar(OperationResult.Error("La asignatura no existe."));
        return asignatura;
    }

    private (Asignatura, Grupo) PedirGrupo()
    {
        Asignatura asignatura = PedirAsignatura();
        if (asignatura == null) return (null, null);
        if (asignatura.Grupos.Length == 0)
        {
            Consola.Mostrar(OperationResult.Error("La asignatura no tiene grupos (opción 2)."));
            return (asignatura, null);
        }
        Console.WriteLine("Grupos: " + string.Join(", ", asignatura.Grupos.Select(g => g.Codigo)));
        Grupo grupo = asignatura.BuscarGrupo(Consola.Leer("Código de grupo"));
        if (grupo == null)
            Consola.Mostrar(OperationResult.Error("El grupo no existe."));
        return (asignatura, grupo);
    }

    private void CrearGrupo()
    {
        Consola.Titulo("Crear grupo");
        Asignatura asignatura = PedirAsignatura();
        if (asignatura != null)
            Consola.Mostrar(asignatura.AgregarGrupo(Consola.Leer("Código del nuevo grupo")));
    }

    private void AgregarEstudiantes()
    {
        Consola.Titulo("Agregar estudiantes");
        var (asignatura, grupo) = PedirGrupo();
        if (grupo == null) return;

        Console.WriteLine("Escriba la lista. Deje la matrícula vacía para terminar.");
        while (true)
        {
            string matricula = Consola.Leer("\nMatrícula");
            if (matricula.Length == 0) break;
            string nombre = Consola.LeerObligatorio("Nombre completo");
            string tipo = Consola.Leer("Tipo (1 = Presencial, 2 = A distancia)");

            // La variable es del tipo base; el objeto es de una clase derivada.
            Estudiante estudiante;
            if (tipo == "1")
                estudiante = new EstudiantePresencial(matricula, nombre, Consola.LeerObligatorio("Aula"));
            else if (tipo == "2")
                estudiante = new EstudianteDistancia(matricula, nombre, Consola.LeerObligatorio("Correo"));
            else
            {
                Consola.Mostrar(OperationResult.Error("Tipo no válido; no se agregó el estudiante."));
                continue;
            }
            Consola.Mostrar(asignatura.Inscribir(grupo.Codigo, estudiante));
        }
    }

    private void RegistrarCalificaciones()
    {
        Consola.Titulo("Registrar calificaciones");
        var (_, grupo) = PedirGrupo();
        if (grupo == null) return;
        if (grupo.Estudiantes.Length == 0)
        {
            Consola.Mostrar(OperationResult.Error("El grupo no tiene estudiantes (opción 3)."));
            return;
        }

        string tipo = Consola.Leer("Evaluación (1 = Examen, 2 = Práctica)");
        if (tipo != "1" && tipo != "2")
        {
            Consola.Mostrar(OperationResult.Error("Tipo de evaluación no válido."));
            return;
        }
        string titulo = Consola.LeerObligatorio("Título (ej. Parcial 1)");

        Console.WriteLine("Escriba la nota de cada estudiante (vacío = omitir).");
        foreach (Estudiante estudiante in grupo.Estudiantes)
        {
            while (true)
            {
                string texto = Consola.Leer($"{estudiante.Identificacion} {estudiante.Nombre}");
                if (texto.Length == 0) break;

                OperationResult nota = Consola.ConvertirNota(texto);
                if (!nota.success) { Consola.Mostrar(nota); continue; } // se vuelve a pedir

                Evaluacion evaluacion = tipo == "1"
                    ? new Examen(titulo, (double)nota.data)
                    : new Practica(titulo, (double)nota.data);
                Consola.Mostrar(estudiante.RegistrarEvaluacion(evaluacion));
                break;
            }
        }
    }

    private static string Formato(double? valor) => valor.HasValue ? valor.Value.ToString("F2") : "--";

    private void ListarCalificaciones()
    {
        Consola.Titulo("Listado de calificaciones");
        var (asignatura, grupo) = PedirGrupo();
        if (grupo == null) return;
        if (grupo.Estudiantes.Length == 0)
        {
            Consola.Mostrar(OperationResult.Error("El grupo no tiene estudiantes."));
            return;
        }

        Console.WriteLine($"\n{asignatura.Nombre} - Grupo {grupo.Codigo}");
        const string fila = "{0,-11} {1,-20} {2,-12} {3,7} {4,7} {5,7}  {6}";
        Console.WriteLine(fila, "Matrícula", "Nombre", "Modalidad", "Exám.", "Práct.", "Final", "Estado");
        Console.WriteLine(new string('-', 86));
        foreach (Estudiante e in grupo.Estudiantes)
        {
            double? final = e.CalcularNotaFinal(); // peso según la modalidad
            string estado = !final.HasValue ? "Sin notas" : e.Aprobado ? "Aprobado" : "Reprobado";
            if (e.EsProvisional) estado += " *";
            string nombre = e.Nombre.Length > 20 ? e.Nombre[..20] : e.Nombre;
            Console.WriteLine(fila, e.Identificacion, nombre, e.Modalidad,
                Formato(e.PromedioExamenes), Formato(e.PromedioPracticas), Formato(final), estado);
        }
        if (grupo.Estudiantes.Any(e => e.EsProvisional))
            Console.WriteLine("* Provisional: falta un tipo de evaluación.");

        Console.WriteLine("\nDatos de los estudiantes:");
        foreach (Estudiante e in grupo.Estudiantes)
            Console.WriteLine("  " + e.MostrarDatos()); // versión sobrescrita de cada clase
    }

    private void MostrarPorcentajes()
    {
        Consola.Titulo("Porcentaje de aprobados (nota >= 70)");
        Asignatura asignatura = PedirAsignatura();
        if (asignatura == null) return;
        if (asignatura.Grupos.Length == 0)
        {
            Consola.Mostrar(OperationResult.Error("La asignatura no tiene grupos."));
            return;
        }
        foreach (Grupo grupo in asignatura.Grupos)
        {
            Console.WriteLine($"Grupo {grupo.Codigo}:");
            Consola.Mostrar(grupo.CalcularPorcentajeAprobados());
        }
    }
}

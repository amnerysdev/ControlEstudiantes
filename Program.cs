using System.Text;
using ControlEstudiantes.Modelos;
using ControlEstudiantes.UI;

Console.OutputEncoding = Encoding.UTF8;

Consola.Titulo("Sistema de control de estudiantes");
string codigo = Consola.LeerObligatorio("Código del docente");
string nombre = Consola.LeerObligatorio("Nombre del docente");

new Menu(new Docente(codigo, nombre)).Ejecutar();
Console.WriteLine("Hasta luego.");

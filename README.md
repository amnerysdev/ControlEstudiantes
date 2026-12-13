# Control de estudiantes para docentes

Aplicación de consola en C# (.NET 8) que aplica herencia, polimorfismo y encapsulamiento.
Todo se guarda en memoria con arreglos (sin base de datos).

## Ejecutar

    dotnet run

## Funciones

1. Crear asignaturas y grupos.
2. Agregar estudiantes (presenciales o a distancia).
3. Registrar exámenes y prácticas.
4. Listar calificaciones por grupo.
5. Calcular el porcentaje de aprobados (nota >= 70).

## Criterios de cálculo

| Modalidad   | Exámenes | Prácticas |
|-------------|----------|-----------|
| Presencial  | 60 %     | 40 %      |
| A distancia | 40 %     | 60 %      |

Si falta un tipo de evaluación la nota es provisional. Un estudiante sin notas cuenta como no aprobado.

## Estructura

- `Modelos/`: clases del dominio y `OperationResult`.
- `UI/`: menú y lectura por teclado.

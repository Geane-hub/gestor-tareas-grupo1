
var tareas = new List<string> { "Estudiar Git", "Hacer el deber" };

Console.WriteLine("=== GESTOR DE TAREAS ===");
Console.WriteLine("1. Listar tareas");
Console.Write("Elige una opción: ");
var opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        // Lógica para listar tareas
        break;
    default:
        Console.WriteLine("Opción no válida.");
        break;
}


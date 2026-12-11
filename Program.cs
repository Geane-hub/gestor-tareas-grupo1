
var tareas = new List<string> { "Estudiar Git", "Hacer el deber" };

Console.WriteLine("=== GESTOR DE TAREAS ===");
Console.WriteLine("1. Listar tareas");
Console.Write("Elige una opción: ");
var opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        Console.WriteLine("\n--- Lista de Tareas ---");
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas pendientes.");
        }
        else
        {
            for (int i = 0; i < tareas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tareas[i]}");
            }
        }
        break;

    default:
        Console.WriteLine("Opción no válida.");
        break;
}


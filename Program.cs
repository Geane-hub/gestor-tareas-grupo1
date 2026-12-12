
using System;
using System.Collections.Generic;
using System.Linq;

var tareas = new List<string>
{
    "Estudiar Git",
    "Hacer el deber"
};

var tareasHechas = new List<bool>
{
    false,
    false
};

var prioridades = new List<string>
{
    "Alta",
    "Baja"
};

string opcion;

do
{
    Console.WriteLine("\n=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Listar tareas");
    Console.WriteLine("2. Marcar tarea como hecha");
    Console.WriteLine("3. Salir");
    Console.Write("Elige una opción: ");

    opcion = Console.ReadLine() ?? "";

    switch (opcion)
    {
        case "1":
            Console.WriteLine("\n--- LISTA DE TAREAS POR PRIORIDAD ---");

            var tareasOrdenadas = Enumerable.Range(0, tareas.Count)
                .OrderBy(i =>
                    prioridades[i] == "Alta" ? 1 :
                    prioridades[i] == "Media" ? 2 : 3);

            foreach (int i in tareasOrdenadas)
            {
                string estado = tareasHechas[i] ? "Completada" : "Pendiente";

                Console.WriteLine(
                    $"{i + 1}. {tareas[i]} | Prioridad: {prioridades[i]} | Estado: {estado}");
            }
            break;

        case "2":
            Console.WriteLine("\n--- MARCAR TAREA COMO HECHA ---");

            for (int i = 0; i < tareas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tareas[i]}");
            }

            Console.Write("Ingrese el número de la tarea: ");

            if (int.TryParse(Console.ReadLine(), out int numero))
            {
                if (numero >= 1 && numero <= tareas.Count)
                {
                    tareasHechas[numero - 1] = true;
                    Console.WriteLine("¡Tarea marcada como hecha!");
                }
                else
                {
                    Console.WriteLine("Número no válido.");
                }
            }
            else
            {
                Console.WriteLine("Debe ingresar un número válido.");
            }
            break;

        case "3":
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

} while (opcion != "3");

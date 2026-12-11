
using System;
using System.Collections.Generic;

var tareas = new List<string> { "Estudiar Git", "Hacer el deber" };
var tareasHechas = new List<bool> { false, false };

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
            Console.WriteLine("\n--- Lista de Tareas ---");

            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas registradas.");
            }
            if (tareasHechas.TrueForAll(hecha => hecha))
            {
                Console.WriteLine("Todas las tareas ya están completadas.");
                break;
            }
            else
            {
                for (int i = 0; i < tareas.Count; i++)
                {
                    string estado = tareasHechas[i] ? "Hecha" : "Pendiente";
                    Console.WriteLine($"{i + 1}. {tareas[i]} - {estado}");
                }
            }
            break;

        case "2":
            Console.WriteLine("\n--- Marcar tarea como hecha ---");

            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas para marcar.");
                break;
            }

            for (int i = 0; i < tareas.Count; i++)
            {
                string estado = tareasHechas[i] ? "Hecha" : "Pendiente";
                Console.WriteLine($"{i + 1}. {tareas[i]} - {estado}");
            }

            Console.Write("Ingrese el número de la tarea: ");

            if (int.TryParse(Console.ReadLine(), out int numero))
            {
                if (numero >= 1 && numero <= tareas.Count)
                {
                    if (tareasHechas[numero - 1])
                    {
                        Console.WriteLine("Esta tarea ya está completada.");
                    }
                    else
                    {
                        tareasHechas[numero - 1] = true;
                        Console.WriteLine("¡Tarea marcada como hecha!");
                    }
                }
                else
                {
                    Console.WriteLine("Número de tarea no válido.");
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


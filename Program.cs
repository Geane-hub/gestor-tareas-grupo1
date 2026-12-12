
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

var prioridades = new List<int>
{
    1,
    3
};

string opcion;

do
{
    Console.WriteLine("\n=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Listar tareas");
    Console.WriteLine("2. Marcar tarea como hecha");
    Console.WriteLine("3. Agregar tarea");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Elige una opción: ");

    opcion = Console.ReadLine() ?? "";

    switch (opcion)
    {
        case "1":
            Console.WriteLine("\n--- LISTA DE TAREAS POR PRIORIDAD ---");

            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas registradas.");
            }
            else
            {
                var tareasOrdenadas = Enumerable.Range(0, tareas.Count)
                    .OrderBy(i => prioridades[i]);

                foreach (int i in tareasOrdenadas)
                {
                    string estado = tareasHechas[i] ? "Completada" : "Pendiente";

                    string prioridadTexto = prioridades[i] switch
                    {
                        1 => "Alta",
                        2 => "Media",
                        3 => "Baja",
                        _ => "No definida"
                    };

                    Console.WriteLine(
                        $"{i + 1}. {tareas[i]} | Prioridad: {prioridadTexto} | Estado: {estado}");
                }
            }
            break;

        case "2":
            Console.WriteLine("\n--- MARCAR TAREA COMO HECHA ---");

            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas para marcar.");
                break;
            }

            for (int i = 0; i < tareas.Count; i++)
            {
                string estado = tareasHechas[i] ? "Completada" : "Pendiente";
                Console.WriteLine($"{i + 1}. {tareas[i]} - {estado}");
            }

            if (tareasHechas.TrueForAll(hecha => hecha))
            {
                Console.WriteLine("Todas las tareas ya están completadas.");
                break;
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
            Console.WriteLine("\n--- AGREGAR TAREA ---");

            Console.Write("Ingrese el nombre de la tarea: ");
            string nombre = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre de la tarea no puede estar vacío.");
                break;
            }

            Console.WriteLine("Prioridades:");
            Console.WriteLine("1. Alta");
            Console.WriteLine("2. Media");
            Console.WriteLine("3. Baja");
            Console.Write("Seleccione la prioridad: ");

            if (int.TryParse(Console.ReadLine(), out int prioridad))
            {
                if (prioridad >= 1 && prioridad <= 3)
                {
                    tareas.Add(nombre);
                    tareasHechas.Add(false);
                    prioridades.Add(prioridad);

                    Console.WriteLine("¡Tarea agregada correctamente!");
                }
                else
                {
                    Console.WriteLine("La prioridad debe estar entre 1 y 3.");
                }
            }
            else
            {
                Console.WriteLine("Debe ingresar un número válido.");
            }
            break;

        case "4":
            Console.WriteLine("\n--- ELIMINAR TAREA ---");

            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas para eliminar.");
                break;
            }

            // Mostrar las tareas disponibles
            for (int i = 0; i < tareas.Count; i++)
            {
                string estado = tareasHechas[i] ? "Completada" : "Pendiente";
                Console.WriteLine($"{i + 1}. {tareas[i]} - {estado}");
            }

            Console.Write("Ingrese el número de la tarea que desea eliminar: ");

            if (int.TryParse(Console.ReadLine(), out int numeroEliminar))
            {
                if (numeroEliminar >= 1 && numeroEliminar <= tareas.Count)
                {
                    int indice = numeroEliminar - 1;

                    Console.Write(
                        $"¿Está seguro de eliminar '{tareas[indice]}'? (S/N): ");

                    string confirmacion = Console.ReadLine()?.Trim().ToUpper() ?? "";

                    if (confirmacion == "S")
                    {
                    tareas.RemoveAt(indice);
                    tareasHechas.RemoveAt(indice);
                    prioridades.RemoveAt(indice);

                    Console.WriteLine("¡Tarea eliminada correctamente!");

                    if (tareas.Count == 0)
                    {
                        Console.WriteLine("Ya no quedan tareas registradas.");
                    }
                    else
                    {
                        Console.WriteLine("\n--- TAREAS RESTANTES ---");

                        for (int i = 0; i < tareas.Count; i++)
                        {
                            string estado = tareasHechas[i] ? "Completada" : "Pendiente";
                            Console.WriteLine($"{i + 1}. {tareas[i]} - {estado}");
                        }
                    }
                    }
                    else
                    {
                        Console.WriteLine("Eliminación cancelada.");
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

        case "5":
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

} while (opcion != "5");

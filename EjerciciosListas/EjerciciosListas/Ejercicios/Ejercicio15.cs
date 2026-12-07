using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio15
    {
        public static void Ejecutar()
        {
            List<string> alumnos = new List<string>();
            string? opcion;

            do
            {
                Console.WriteLine("
=== 15. SISTEMA DE ALUMNOS ===");
                Console.WriteLine("1 - Agregar alumno");
                Console.WriteLine("2 - Mostrar alumnos");
                Console.WriteLine("3 - Buscar alumno");
                Console.WriteLine("4 - Eliminar alumno");
                Console.WriteLine("5 - Ordenar alumnos");
                Console.WriteLine("6 - Mostrar cantidad de alumnos");
                Console.WriteLine("7 - Eliminar todos los alumnos");
                Console.WriteLine("0 - Salir");
                Console.Write("Seleccione una opción: ");

                opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Nombre del alumno a agregar: ");
                        string? nuevo = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(nuevo))
                        {
                            alumnos.Add(nuevo);
                            Console.WriteLine($"Alumno "{nuevo}" agregado.");
                        }
                        else
                        {
                            Console.WriteLine("El nombre no puede estar vacío.");
                        }
                        break;

                    case "2":
                        if (alumnos.Count == 0)
                        {
                            Console.WriteLine("No hay alumnos registrados.");
                        }
                        else
                        {
                            Console.WriteLine("Lista de alumnos:");
                            foreach (string alumno in alumnos)
                            {
                                Console.WriteLine($"- {alumno}");
                            }
                        }
                        break;

                    case "3":
                        Console.Write("Nombre del alumno a buscar: ");
                        string? buscado = Console.ReadLine()?.Trim();
                        bool existe = !string.IsNullOrWhiteSpace(buscado) &&
                            alumnos.Exists(a => a.Equals(buscado, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(existe
                            ? $"El alumno "{buscado}" está registrado."
                            : $"No se encontró al alumno "{buscado}".");
                        break;

                    case "4":
                        Console.Write("Nombre del alumno a eliminar: ");
                        string? aEliminar = Console.ReadLine()?.Trim();
                        int indice = string.IsNullOrWhiteSpace(aEliminar)
                            ? -1
                            : alumnos.FindIndex(a => a.Equals(aEliminar, StringComparison.OrdinalIgnoreCase));
                        if (indice >= 0)
                        {
                            string eliminado = alumnos[indice];
                            alumnos.RemoveAt(indice);
                            Console.WriteLine($"Alumno "{eliminado}" eliminado.");
                        }
                        else
                        {
                            Console.WriteLine($"No se encontró al alumno "{aEliminar}".");
                        }
                        break;

                    case "5":
                        alumnos.Sort(StringComparer.OrdinalIgnoreCase);
                        Console.WriteLine("Lista de alumnos ordenada alfabéticamente.");
                        break;

                    case "6":
                        Console.WriteLine($"Cantidad de alumnos registrados: {alumnos.Count}");
                        break;

                    case "7":
                        alumnos.Clear();
                        Console.WriteLine("Se eliminaron todos los alumnos de la lista.");
                        break;

                    case "0":
                        Console.WriteLine("Saliendo del sistema de alumnos...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            } while (opcion != "0");
        }
    }
}

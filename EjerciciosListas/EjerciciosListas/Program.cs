using System;
using EjerciciosListas.Ejercicios;

namespace EjerciciosListas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== EJERCICIOS DE LISTAS EN C# ===");
                Console.WriteLine(" 1 - Lista de invitados");
                Console.WriteLine(" 2 - Cantidad de materias");
                Console.WriteLine(" 3 - Buscar un producto");
                Console.WriteLine(" 4 - Eliminar una materia");
                Console.WriteLine(" 5 - Eliminar por posición");
                Console.WriteLine(" 6 - Agregar un elemento en el lugar correcto");
                Console.WriteLine(" 7 - Encontrar la posición de un elemento");
                Console.WriteLine(" 8 - Ordenar precios");
                Console.WriteLine(" 9 - Invertir el orden de llegada");
                Console.WriteLine("10 - Limpiar una lista de compras");
                Console.WriteLine("11 - Buscar la primera nota aprobada");
                Console.WriteLine("12 - Obtener solamente los aprobados");
                Console.WriteLine("13 - Eliminar productos sin stock");
                Console.WriteLine("14 - Registro de temperaturas");
                Console.WriteLine("15 - Sistema de alumnos");
                Console.WriteLine(" 0 - Salir");
                Console.Write("
Seleccione una opción: ");

                string? opcion = Console.ReadLine()?.Trim();
                Console.Clear();

                switch (opcion)
                {
                    case "1": Ejercicio01.Ejecutar(); break;
                    case "2": Ejercicio02.Ejecutar(); break;
                    case "3": Ejercicio03.Ejecutar(); break;
                    case "4": Ejercicio04.Ejecutar(); break;
                    case "5": Ejercicio05.Ejecutar(); break;
                    case "6": Ejercicio06.Ejecutar(); break;
                    case "7": Ejercicio07.Ejecutar(); break;
                    case "8": Ejercicio08.Ejecutar(); break;
                    case "9": Ejercicio09.Ejecutar(); break;
                    case "10": Ejercicio10.Ejecutar(); break;
                    case "11": Ejercicio11.Ejecutar(); break;
                    case "12": Ejercicio12.Ejecutar(); break;
                    case "13": Ejercicio13.Ejecutar(); break;
                    case "14": Ejercicio14.Ejecutar(); break;
                    case "15": Ejercicio15.Ejecutar(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine("
Presione cualquier tecla para volver al menú...");
                Console.ReadKey(true);
            }
        }
    }
}

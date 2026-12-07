using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio12
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 12. Obtener solamente los aprobados ===");
            List<int> notas = new List<int> { 3, 8, 4, 6, 9, 2, 7 };

            List<int> aprobados = notas.FindAll(n => n >= 6);

            Console.WriteLine("Notas aprobadas:");
            foreach (int nota in aprobados)
            {
                Console.WriteLine($"- {nota}");
            }
        }
    }
}

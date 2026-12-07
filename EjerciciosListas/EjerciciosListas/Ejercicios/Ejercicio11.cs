using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio11
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 11. Buscar la primera nota aprobada ===");
            List<int> notas = new List<int> { 3, 4, 7, 5, 8, 9 };

            int primeraAprobada = notas.Find(n => n >= 6);
            Console.WriteLine($"Primera nota aprobada (>= 6): {primeraAprobada}");
        }
    }
}

using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio09
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 9. Invertir el orden de llegada ===");
            List<string> participantes = new List<string>
            {
                "Ana",
                "Pedro",
                "Juan",
                "Lucía",
                "Carlos"
            };

            Console.WriteLine("Orden inverso (del último al primero):");
            for (int i = participantes.Count - 1; i >= 0; i--)
            {
                Console.WriteLine($"- {participantes[i]}");
            }
        }
    }
}

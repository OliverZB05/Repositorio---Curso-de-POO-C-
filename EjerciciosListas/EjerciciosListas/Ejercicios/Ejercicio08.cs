using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio08
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 8. Ordenar precios ===");
            List<int> precios = new List<int> { 2500, 800, 1200, 5000, 1750 };

            precios.Sort();

            Console.WriteLine("Precios ordenados de menor a mayor:");
            foreach (int precio in precios)
            {
                Console.WriteLine($"- ${precio}");
            }
        }
    }
}

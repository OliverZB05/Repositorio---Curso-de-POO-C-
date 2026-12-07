using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio13
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 13. Eliminar productos sin stock ===");
            List<int> stock = new List<int> { 10, 0, 4, 0, 8, 3, 0, 15 };

            stock.RemoveAll(cantidad => cantidad == 0);

            Console.WriteLine("Stock disponible (sin ceros):");
            foreach (int cantidad in stock)
            {
                Console.WriteLine($"- {cantidad}");
            }
        }
    }
}

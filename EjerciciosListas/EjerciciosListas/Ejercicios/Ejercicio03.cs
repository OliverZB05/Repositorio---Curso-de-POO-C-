using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio03
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 3. Buscar un producto ===");
            List<string> productos = new List<string>
            {
                "Mouse",
                "Teclado",
                "Monitor",
                "Auriculares"
            };

            Console.Write("Ingrese el nombre de un producto: ");
            string? buscado = Console.ReadLine()?.Trim();

            bool encontrado = !string.IsNullOrEmpty(buscado) &&
                productos.Exists(p => p.Equals(buscado, StringComparison.OrdinalIgnoreCase));

            if (encontrado)
            {
                Console.WriteLine($"El producto "{buscado}" se encuentra en la lista.");
            }
            else
            {
                Console.WriteLine($"El producto "{buscado}" NO se encuentra en la lista.");
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio05
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 5. Eliminar por posición ===");
            List<string> ciudades = new List<string>
            {
                "Buenos Aires",
                "Córdoba",
                "Rosario",
                "Mendoza",
                "Salta"
            };

            Console.WriteLine("Lista antes de eliminar:");
            MostrarLista(ciudades);

            ciudades.RemoveAt(2);

            Console.WriteLine("
Lista después de eliminar la posición 2:");
            MostrarLista(ciudades);
        }

        private static void MostrarLista(List<string> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"[{i}] {lista[i]}");
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio04
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 4. Eliminar una materia ===");
            List<string> materias = new List<string>
            {
                "Programación",
                "Matemática",
                "Inglés",
                "Base de Datos"
            };

            materias.Remove("Inglés");

            Console.WriteLine("Materias restantes:");
            foreach (string materia in materias)
            {
                Console.WriteLine($"- {materia}");
            }
        }
    }
}

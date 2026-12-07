using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio02
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 2. Cantidad de materias ===");
            List<string> materias = new List<string>
            {
                "Programación I",
                "Base de Datos",
                "Matemática",
                "Inglés Técnico",
                "Sistemas Operativos"
            };

            Console.WriteLine($"Cantidad de materias cargadas: {materias.Count}");
        }
    }
}

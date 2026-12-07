using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio06
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 6. Agregar un elemento en el lugar correcto ===");
            List<string> dias = new List<string>
            {
                "Lunes",
                "Martes",
                "Jueves",
                "Viernes"
            };

            int posicionJueves = dias.IndexOf("Jueves");
            dias.Insert(posicionJueves, "Miércoles");

            foreach (string dia in dias)
            {
                Console.WriteLine($"- {dia}");
            }
        }
    }
}

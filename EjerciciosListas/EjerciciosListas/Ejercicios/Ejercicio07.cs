using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio07
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 7. Encontrar la posición de un elemento ===");
            List<string> marcas = new List<string>
            {
                "Ford",
                "Toyota",
                "Fiat",
                "Chevrolet",
                "Volkswagen"
            };

            int posicion = marcas.IndexOf("Fiat");
            Console.WriteLine($""Fiat" se encuentra en la posición: {posicion}");
        }
    }
}

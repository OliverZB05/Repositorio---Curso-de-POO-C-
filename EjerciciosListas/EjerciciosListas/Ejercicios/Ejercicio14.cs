using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio14
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 14. Registro de temperaturas ===");
            List<double> temperaturas = new List<double>();

            for (int i = 1; i <= 5; i++)
            {
                double temp;
                while (true)
                {
                    Console.Write($"Ingrese la temperatura del día {i}: ");
                    if (double.TryParse(Console.ReadLine(), out temp))
                    {
                        break;
                    }
                    Console.WriteLine("Valor inválido. Ingrese un número.");
                }
                temperaturas.Add(temp);
            }

            Console.WriteLine("
Temperaturas ingresadas:");
            foreach (double t in temperaturas)
            {
                Console.WriteLine($"- {t} °C");
            }

            Console.WriteLine($"
Cantidad de temperaturas registradas: {temperaturas.Count}");

            temperaturas.Sort();

            Console.WriteLine("
Temperaturas ordenadas de menor a mayor:");
            foreach (double t in temperaturas)
            {
                Console.WriteLine($"- {t} °C");
            }

            Console.WriteLine($"
Temperatura más baja: {temperaturas[0]} °C");
            Console.WriteLine($"Temperatura más alta: {temperaturas[^1]} °C");
        }
    }
}

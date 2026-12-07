using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio01
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 1. Lista de invitados ===");
            List<string> invitados = new List<string>();
            invitados.Add("Ana");
            invitados.Add("Juan");
            invitados.Add("Pedro");
            invitados.Add("Lucía");

            foreach (string nombre in invitados)
            {
                Console.WriteLine($"- {nombre}");
            }
        }
    }
}

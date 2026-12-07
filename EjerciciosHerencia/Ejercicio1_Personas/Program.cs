using System;

namespace Ejercicio1_Personas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Alumno alumno = new Alumno("Lucía Gómez", 20, 10452);
            Profesor profesor = new Profesor("Carlos Méndez", 42, "Programación Orientada a Objetos");

            Console.WriteLine("=== 1. PERSONAS DE UNA INSTITUCIÓN ===");
            Console.WriteLine(alumno.MostrarInformacion());
            Console.WriteLine(profesor.MostrarInformacion());
        }
    }
}

using System;

namespace Ejercicio3_Empleados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Programador prog = new Programador("Martín Silva", 1850000m, "C#");
            Diseñador dis = new Diseñador("Valentina Ruiz", 1650000m, "Figma");

            Console.WriteLine("=== 3. SISTEMA DE EMPLEADOS ===");
            Console.WriteLine(prog.MostrarInformacion());
            Console.WriteLine(dis.MostrarInformacion());
        }
    }
}

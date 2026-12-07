using System;

namespace Ejercicio2_Vehiculos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Auto auto = new Auto("Toyota", "Corolla", 4);
            Moto moto = new Moto("Yamaha", "MT-03", 321);

            Console.WriteLine("=== 2. SISTEMA DE VEHÍCULOS ===");
            Console.WriteLine("Estado inicial:");
            Console.WriteLine(auto.MostrarDatos());
            Console.WriteLine(moto.MostrarDatos());

            auto.Acelerar();       // Aumento predeterminado (+10)
            auto.Acelerar(25f);    // Aumento específico (+25)

            moto.Acelerar(35f);    // Aumento específico (+35)
            moto.Acelerar();       // Aumento predeterminado (+10)

            Console.WriteLine("
Luego de acelerar:");
            Console.WriteLine(auto.MostrarDatos());
            Console.WriteLine(moto.MostrarDatos());
        }
    }
}

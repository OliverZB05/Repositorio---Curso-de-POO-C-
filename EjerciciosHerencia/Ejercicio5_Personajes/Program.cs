using System;

namespace Ejercicio5_Personajes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Guerrero guerrero = new Guerrero("Arthas", 120, 5, 30);
            Mago mago = new Mago("Jaina", 80);

            Console.WriteLine("=== 5. SISTEMA DE PERSONAJES DE VIDEOJUEGO ===");
            Console.WriteLine("Estado inicial:");
            Console.WriteLine(guerrero.MostrarDatos());
            Console.WriteLine(mago.MostrarDatos());

            Console.WriteLine($"
{guerrero.Nombre} realiza ataque predeterminado: {guerrero.Atacar()} de daño.");
            Console.WriteLine(guerrero.MostrarDatos());

            Console.WriteLine($"
{mago.Nombre} realiza ataque específico: {mago.Atacar(45)} de daño.");
            Console.WriteLine(mago.MostrarDatos());

            mago = (Mago)(mago + 20);
            guerrero = (Guerrero)(guerrero + 20);

            Console.WriteLine("
Luego de recuperar +20 de vida:");
            Console.WriteLine(guerrero.MostrarDatos());
            Console.WriteLine(mago.MostrarDatos());
        }
    }
}

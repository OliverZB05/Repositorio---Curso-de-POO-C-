using System;

namespace Ejercicio4_Productos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductoNacional yerba = new ProductoNacional("Yerba Mate 1kg", 4500m, "Misiones");
            ProductoNacional sinPrecio = new ProductoNacional("Aceite de Oliva", "Mendoza");
            ProductoImportado auricular = new ProductoImportado("Auriculares Bluetooth", 85000m, 25500m);

            Console.WriteLine("=== 4. PRODUCTOS DE UN COMERCIO ===");
            Console.WriteLine(yerba.MostrarDatos());
            Console.WriteLine(sinPrecio.MostrarDatos());
            Console.WriteLine(auricular.MostrarDatos());
        }
    }
}

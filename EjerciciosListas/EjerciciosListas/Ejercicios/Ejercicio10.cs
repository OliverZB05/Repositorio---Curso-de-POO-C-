using System;
using System.Collections.Generic;

namespace EjerciciosListas.Ejercicios
{
    public static class Ejercicio10
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 10. Limpiar una lista de compras ===");
            List<string> compras = new List<string>
            {
                "Pan",
                "Leche",
                "Arroz",
                "Fideos",
                "Huevos"
            };

            Console.WriteLine($"Cantidad inicial de productos: {compras.Count}");
            compras.Clear();
            Console.WriteLine($"Cantidad luego de vaciar la lista: {compras.Count}");
        }
    }
}

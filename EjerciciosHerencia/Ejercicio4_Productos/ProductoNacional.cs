namespace Ejercicio4_Productos
{
    public class ProductoNacional : Producto
    {
        private string provinciaOrigen;

        public string ProvinciaOrigen => provinciaOrigen;

        public ProductoNacional(string nombre, string provinciaOrigen)
            : base(nombre)
        {
            this.provinciaOrigen = provinciaOrigen;
        }

        public ProductoNacional(string nombre, decimal precio, string provinciaOrigen)
            : base(nombre, precio)
        {
            this.provinciaOrigen = provinciaOrigen;
        }

        public override string MostrarDatos()
        {
            return $"[Nacional] {base.MostrarDatos()} | Provincia: {provinciaOrigen}";
        }
    }
}

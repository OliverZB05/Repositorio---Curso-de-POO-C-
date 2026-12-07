namespace Ejercicio4_Productos
{
    public class Producto
    {
        protected string nombre;
        protected decimal precio;

        public string Nombre => nombre;
        public decimal Precio => precio;

        public Producto(string nombre)
            : this(nombre, 0m)
        {
        }

        public Producto(string nombre, decimal precio)
        {
            this.nombre = nombre;
            this.precio = precio >= 0 ? precio : 0m;
        }

        public virtual decimal ObtenerPrecioFinal()
        {
            return precio;
        }

        public virtual string MostrarDatos()
        {
            return $"Producto: {nombre} | Precio base: ${precio:0.00} | Precio final: ${ObtenerPrecioFinal():0.00}";
        }
    }
}

namespace Ejercicio4_Productos
{
    public class ProductoImportado : Producto
    {
        private decimal impuestoImportacion;

        public decimal ImpuestoImportacion => impuestoImportacion;

        public ProductoImportado(string nombre, decimal impuestoImportacion)
            : base(nombre)
        {
            this.impuestoImportacion = impuestoImportacion >= 0 ? impuestoImportacion : 0m;
        }

        public ProductoImportado(string nombre, decimal precio, decimal impuestoImportacion)
            : base(nombre, precio)
        {
            this.impuestoImportacion = impuestoImportacion >= 0 ? impuestoImportacion : 0m;
        }

        public override decimal ObtenerPrecioFinal()
        {
            return precio + impuestoImportacion;
        }

        public override string MostrarDatos()
        {
            return $"[Importado] {base.MostrarDatos()} | Impuesto: ${impuestoImportacion:0.00}";
        }
    }
}

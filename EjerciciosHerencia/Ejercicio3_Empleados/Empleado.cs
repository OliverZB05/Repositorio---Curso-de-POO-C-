namespace Ejercicio3_Empleados
{
    public class Empleado
    {
        protected string nombre;
        protected decimal sueldo;

        public string Nombre => nombre;
        public decimal Sueldo => sueldo;

        public Empleado(string nombre, decimal sueldo)
        {
            this.nombre = nombre;
            this.sueldo = sueldo >= 0 ? sueldo : 0;
        }

        public virtual string MostrarInformacion()
        {
            return $"Nombre: {nombre} | Sueldo: ${sueldo:0.00}";
        }
    }
}

namespace Ejercicio2_Vehiculos
{
    public class Auto : Vehiculo
    {
        private int cantidadPuertas;

        public int CantidadPuertas => cantidadPuertas;

        public Auto(string marca, string modelo, int cantidadPuertas, float velocidadActual = 0)
            : base(marca, modelo, velocidadActual)
        {
            this.cantidadPuertas = cantidadPuertas;
        }

        public override string MostrarDatos()
        {
            return $"[Auto] {base.MostrarDatos()} | Puertas: {cantidadPuertas}";
        }
    }
}

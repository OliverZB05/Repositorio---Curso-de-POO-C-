namespace Ejercicio2_Vehiculos
{
    public class Moto : Vehiculo
    {
        private int cilindrada;

        public int Cilindrada => cilindrada;

        public Moto(string marca, string modelo, int cilindrada, float velocidadActual = 0)
            : base(marca, modelo, velocidadActual)
        {
            this.cilindrada = cilindrada;
        }

        public override string MostrarDatos()
        {
            return $"[Moto] {base.MostrarDatos()} | Cilindrada: {cilindrada} cc";
        }
    }
}

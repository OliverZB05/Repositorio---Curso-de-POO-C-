namespace Ejercicio2_Vehiculos
{
    public class Vehiculo
    {
        protected string marca;
        protected string modelo;
        protected float velocidadActual;

        public string Marca => marca;
        public string Modelo => modelo;
        public float VelocidadActual => velocidadActual;

        public Vehiculo(string marca, string modelo, float velocidadActual = 0)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.velocidadActual = velocidadActual >= 0 ? velocidadActual : 0;
        }

        // Aumento predeterminado de velocidad.
        public void Acelerar()
        {
            Acelerar(10f);
        }

        // Aumento específico de velocidad.
        public void Acelerar(float incremento)
        {
            if (incremento > 0)
            {
                velocidadActual += incremento;
            }
        }

        public virtual string MostrarDatos()
        {
            return $"{marca} {modelo} | Velocidad actual: {velocidadActual} km/h";
        }
    }
}

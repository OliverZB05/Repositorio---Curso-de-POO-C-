using System.Text;

namespace Ejercicio1_Personas
{
    public class Persona
    {
        protected string nombre;
        protected int edad;

        public string Nombre => nombre;
        public int Edad => edad;

        public Persona(string nombre, int edad)
        {
            this.nombre = nombre;
            this.edad = edad;
        }

        public virtual string MostrarInformacion()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Nombre: {nombre} | Edad: {edad}");
            return sb.ToString();
        }
    }
}

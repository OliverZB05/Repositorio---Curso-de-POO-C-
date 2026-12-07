namespace Ejercicio1_Personas
{
    public class Alumno : Persona
    {
        private int legajo;

        public int Legajo => legajo;

        public Alumno(string nombre, int edad, int legajo)
            : base(nombre, edad)
        {
            this.legajo = legajo;
        }

        public override string MostrarInformacion()
        {
            return $"[Alumno] {base.MostrarInformacion()} | Legajo: {legajo}";
        }
    }
}

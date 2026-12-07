namespace Ejercicio1_Personas
{
    public class Profesor : Persona
    {
        private string materia;

        public string Materia => materia;

        public Profesor(string nombre, int edad, string materia)
            : base(nombre, edad)
        {
            this.materia = materia;
        }

        public override string MostrarInformacion()
        {
            return $"[Profesor] {base.MostrarInformacion()} | Materia: {materia}";
        }
    }
}

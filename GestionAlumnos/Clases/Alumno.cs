namespace Clases
{
    public class Alumno
    {
        private int legajo;
        private string nombre = string.Empty;
        private string apellido = string.Empty;
        private double nota;

        public Alumno()
        {
        }

        public Alumno(string nombre, string apellido, double nota)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Nota = nota;
        }

        public Alumno(int legajo, string nombre, string apellido, double nota)
            : this(nombre, apellido, nota)
        {
            this.Legajo = legajo;
        }

        public int Legajo
        {
            get => legajo;
            set => legajo = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        public string Apellido
        {
            get => apellido;
            set => apellido = value;
        }

        public double Nota
        {
            get => nota;
            set => nota = value;
        }

        public override string ToString()
        {
            return $"{Legajo} - {Apellido}, {Nombre} - Nota: {Nota:0.##}";
        }
    }
}

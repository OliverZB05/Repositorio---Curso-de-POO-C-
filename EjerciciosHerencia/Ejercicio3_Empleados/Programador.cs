namespace Ejercicio3_Empleados
{
    public class Programador : Empleado
    {
        private string lenguajePrincipal;

        public string LenguajePrincipal => lenguajePrincipal;

        public Programador(string nombre, decimal sueldo, string lenguajePrincipal)
            : base(nombre, sueldo)
        {
            this.lenguajePrincipal = lenguajePrincipal;
        }

        public override string MostrarInformacion()
        {
            return $"[Programador] {base.MostrarInformacion()} | Lenguaje principal: {lenguajePrincipal}";
        }
    }
}

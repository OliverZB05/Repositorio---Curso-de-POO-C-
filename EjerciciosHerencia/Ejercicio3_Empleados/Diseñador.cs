namespace Ejercicio3_Empleados
{
    public class Diseñador : Empleado
    {
        private string herramientaPrincipal;

        public string HerramientaPrincipal => herramientaPrincipal;

        public Diseñador(string nombre, decimal sueldo, string herramientaPrincipal)
            : base(nombre, sueldo)
        {
            this.herramientaPrincipal = herramientaPrincipal;
        }

        public override string MostrarInformacion()
        {
            return $"[Diseñador] {base.MostrarInformacion()} | Herramienta principal: {herramientaPrincipal}";
        }
    }
}

namespace Ejercicio5_Personajes
{
    public class Guerrero : Personaje
    {
        private int fuerza;

        public int Fuerza => fuerza;

        public Guerrero(string nombre, int fuerza)
            : base(nombre)
        {
            this.fuerza = fuerza;
        }

        public Guerrero(string nombre, int vida, int nivel, int fuerza)
            : base(nombre, vida, nivel)
        {
            this.fuerza = fuerza;
        }

        public override int Atacar()
        {
            return Atacar(15 + fuerza / 2);
        }

        public override string MostrarDatos()
        {
            return $"[Guerrero] {base.MostrarDatos()} | Fuerza: {fuerza}";
        }
    }
}

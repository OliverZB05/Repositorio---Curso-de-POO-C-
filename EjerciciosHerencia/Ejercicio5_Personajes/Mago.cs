namespace Ejercicio5_Personajes
{
    public class Mago : Personaje
    {
        private int mana;

        public int Mana => mana;

        public Mago(string nombre, int mana)
            : base(nombre)
        {
            this.mana = mana;
        }

        public Mago(string nombre, int vida, int nivel, int mana)
            : base(nombre, vida, nivel)
        {
            this.mana = mana;
        }

        public override int Atacar()
        {
            return Atacar(12 + mana / 5);
        }

        public override string MostrarDatos()
        {
            return $"[Mago] {base.MostrarDatos()} | Maná: {mana}";
        }
    }
}

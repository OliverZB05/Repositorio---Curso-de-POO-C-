namespace Ejercicio5_Personajes
{
    public class Personaje
    {
        protected string nombre;
        protected int vida;
        protected int nivel;

        public string Nombre => nombre;
        public int Vida => vida;
        public int Nivel => nivel;

        public Personaje(string nombre)
            : this(nombre, 100, 1)
        {
        }

        public Personaje(string nombre, int vida, int nivel)
        {
            this.nombre = nombre;
            this.vida = vida > 0 ? vida : 100;
            this.nivel = nivel > 0 ? nivel : 1;
        }

        public virtual int Atacar()
        {
            return Atacar(10);
        }

        public virtual int Atacar(int danio)
        {
            return danio > 0 ? danio : 0;
        }

        protected void RecuperarVida(int cantidad)
        {
            if (cantidad > 0)
            {
                vida += cantidad;
            }
        }

        public static Personaje operator +(Personaje personaje, int curacion)
        {
            personaje.RecuperarVida(curacion);
            return personaje;
        }

        public virtual string MostrarDatos()
        {
            return $"{nombre} | Vida: {vida} | Nivel: {nivel}";
        }
    }
}

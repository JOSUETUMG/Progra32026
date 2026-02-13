namespace Videojuego
{
   class Mago : Personaje
    {
        public int Mana;
        public string Hechizo;

        public Mago(string nombre, int vida, int ataque, string tipo, int mana, string hechizo) 
            : base(nombre, vida, ataque, tipo)
        {
            Mana = mana;
            Hechizo = hechizo;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Maná: {Mana}");
            Console.WriteLine($"Hechizo: {Hechizo}");
        }
    }
}
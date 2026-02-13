namespace Videojuego
{
    class Guerrero : Personaje
    {
        public int Defensa;
        public string Arma;

        public Guerrero(string nombre, int vida, int ataque, string tipo, int defensa, string arma) 
            : base(nombre, vida, ataque, tipo)
        {
            Defensa = defensa;
            Arma = arma;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Defensa: {Defensa}");
            Console.WriteLine($"Arma: {Arma}");
        }
    }
}

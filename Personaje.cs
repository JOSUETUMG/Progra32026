namespace Videojuego
{
    class Personaje
    {
        public string Nombre;
        public int Vida;
        public int Ataque;
        public string TipoPersonaje;

        public Personaje(string nombre, int vida, int ataque, string tipo)
        {
            Nombre = nombre;
            Vida = vida;
            Ataque = ataque;
            TipoPersonaje = tipo;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Vida: {Vida}");
            Console.WriteLine($"Ataque: {Ataque}");
            Console.WriteLine($"Bando: {TipoPersonaje}");
        }
    }
}
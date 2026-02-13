using System.Collections.Generic;

namespace Videojuego
{
   class Program
    {
        static void Main(string[] args)
        {
            List<Personaje> lista = new List<Personaje>();
            string opcion = "";

            while (opcion != "3")
            {
                Console.Clear();
                Console.WriteLine("--- MENU DE PERSONAJES ---");
                Console.WriteLine("1. Crear personaje");
                Console.WriteLine("2. Mostrar personajes");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione: ");
                opcion = Console.ReadLine();

                if (opcion == "1")
                {
                    Console.WriteLine("\n¿Qué desea crear? (1: Guerrero / 2: Mago): ");
                    string tipoEleccion = Console.ReadLine();

                    Console.Write("Nombre: ");
                    string nom = Console.ReadLine();
                    Console.Write("Vida: ");
                    int vid = int.Parse(Console.ReadLine());
                    Console.Write("Ataque: ");
                    int atq = int.Parse(Console.ReadLine());
                    Console.Write("Bando (Aliado/Villano): ");
                    string ban = Console.ReadLine();

                    if (tipoEleccion == "1")
                    {
                        Console.Write("Defensa: ");
                        int def = int.Parse(Console.ReadLine());
                        Console.Write("Arma: ");
                        string arm = Console.ReadLine();
                        
                        lista.Add(new Guerrero(nom, vid, atq, ban, def, arm));
                    }
                    else
                    {
                        Console.Write("Maná: ");
                        int man = int.Parse(Console.ReadLine());
                        Console.Write("Hechizo: ");
                        string hec = Console.ReadLine();

                        lista.Add(new Mago(nom, vid, atq, ban, man, hec));
                    }
                    Console.WriteLine("\n¡Creado con éxito!");
                }
                else if (opcion == "2")
                {
                    Console.WriteLine("\n--- LISTA DE PERSONAJES ---");
                    foreach (Personaje p in lista)
                    {
                        p.MostrarInformacion();
                        Console.WriteLine("-----------------------");
                    }
                }

                if (opcion != "3")
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}
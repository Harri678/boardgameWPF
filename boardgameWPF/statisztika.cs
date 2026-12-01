using System;
using System.Collections.Generic;
using System.Text;

namespace boardgameWPF
{
    internal class statisztika
    {
        public static List<Boardgame> boardgames = new List<Boardgame>();

        public static void Run()
        {
            try
            {
                boardgames = Database.GetBoardgames();

                TarsasJatekokSzama();
                LegtobbJatekos();
                KeresesKategoriaAlapjan();
            }
            catch (Exception e)
            {
                    Console.WriteLine("Nem sikerult kapcsolodni az adatbazishoz");
                    Console.WriteLine(e.Message);

                    Environment.Exit(1);  
            }
        }

        private static void TarsasJatekokSzama()
        {
            int db = boardgames.Count();
            Console.WriteLine($"Tarsasok szama: {db}");
        }

        private static void LegtobbJatekos()
        {
            var ans = boardgames.MaxBy(b => b.Players);

            Console.WriteLine(ans.Players);
            Console.WriteLine(ans.Category);
            Console.WriteLine(ans.Name);
        }

        private static void KeresesKategoriaAlapjan()
        {
            Console.Write("Add meg a keresett kategóriát: ");
            string kategoria = Console.ReadLine();

            var talalatok = boardgames.Where(b => b.Category == kategoria).ToList();

            if (talalatok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen kategóriájú társasjáték.");
            }
            else
            {
                foreach (var jatek in talalatok)
                {
                    Console.WriteLine($"{jatek.Name} - {jatek.Players} játékos");
                }
            }
        }
    }
}

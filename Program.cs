



namespace NASACLI_13B
{
    public class Program
    {
        public static List<Kuldetes> kuldetesek = new List<Kuldetes>();
        public static void Main(string[] args)
        {
            Beolvas();
            Feladat3();
            Feladat4();
            Feladat5();
            Feladat6();
        }

        private static void Feladat6()
        {
            var legkisebb = kuldetesek.MinBy(y => y.HasznosTeher);
            Console.WriteLine($"6.feladat: A legkisebb hasznos teher: {legkisebb.HasznosTeher} ({legkisebb.Nev})");
        }

        private static void Feladat5()
        {
            Console.WriteLine($"5. feladat: Küldetések kockázati szintjei:");
            foreach (var kuldetes in kuldetesek)
            {

                if (kuldetes.KockazatiSzint() == "Magas")
                {
                    Console.WriteLine($"{kuldetes.Nev}: {kuldetes.KockazatiSzint()}");
                }
            }
        }

        private static void Feladat4()
        {
            
            Kuldetes keresett = null;
            do
            {
                Console.Write($"4. Feladat: Adja meg egy küldetés nevének egy részletét: ");
                string valami = Console.ReadLine();

                //foreach (var item in kuldetesek)
                //{
                //    if (item.Nev.ToLower().Contains(valami.ToLower()))
                //    {
                //        keresett = item;
                //    }
                //}
                keresett = kuldetesek.LastOrDefault(k => k.Nev.ToLower().Contains(valami.ToLower()));
            } while (keresett == null);
            
            Console.WriteLine($"Talált küldetés: {keresett.Nev}, {keresett.Ev}, {keresett.Celpont},{(keresett.Sikeres?"sikeres":"sikertelen")} ");
        }

        private static void Feladat3()
        {
            Console.WriteLine($"3. Feladat: {kuldetesek.Count} küldetés található az állományban.");
        }

        public static void Beolvas()
        {
            string[] sorok = File.ReadAllLines("NASAmissions.txt").Skip(1).ToArray();
            foreach(var s in sorok)
            {
                kuldetesek.Add(new Kuldetes(s));
            }
        }
    }
}
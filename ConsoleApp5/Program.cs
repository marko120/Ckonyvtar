using System.Text.Json;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string json = File.ReadAllText("konyvek.json");
            Konyvtar adat = JsonSerializer.Deserialize<Konyvtar>(json);

            var konyvek = adat.konyvtar;


            Console.WriteLine("IFJÚSÁGI KÖNYVEK:");
            var ifjusagi = konyvek
                .Where(k => k.kategoriak.Contains("Ifjúsági"));

            foreach (var k in ifjusagi)
            {
                Console.WriteLine($"{k.cim} - {k.oldalszam} oldal - {k.ar} Ft");
            }

            Console.WriteLine("\n---------------------\n");


            Console.WriteLine("RENDEZVE ÁR SZERINT:");
            var arSzerint = konyvek
                .OrderBy(k => k.ar);

            foreach (var k in arSzerint)
            {
                Console.WriteLine($"{k.cim} - {k.ar} Ft");
            }

            Console.WriteLine("\n---------------------\n");

            Console.WriteLine("CSOPORTOSÍTÁS OLDALSZÁM SZERINT (100 oldalanként):");

            var csoportok = konyvek
                .GroupBy(k => k.oldalszam / 100)
                .OrderBy(g => g.Key);

            foreach (var csoport in csoportok)
            {
                int alsoHatar = csoport.Key * 100;
                int felsoHatar = alsoHatar + 99;

                Console.WriteLine($"\n{alsoHatar}-{felsoHatar} oldal:");

                foreach (var k in csoport)
                {
                    Console.WriteLine($" - {k.cim} ({k.oldalszam} oldal)");
                }
            }

        }
    }
}

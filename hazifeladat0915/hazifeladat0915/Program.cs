using System;
using System.Collections.Generic;
using System.IO;

namespace Autok
{
    internal class Program
    {
        struct Auto
        {
            public string Rendszam;
            public string Tipus;
            public string Szin;
            public int Evjarat;
            public int Ar;
            public string Hasznalo;
        }

        static void Main(string[] args)
        {
            List<Auto> autok = new List<Auto>();
            Auto egyAuto = new Auto();

            try
            {
                foreach (var sor in File.ReadAllLines("Autok.txt"))
                {
                    string[] seged = sor.Split('\t'); 

                    egyAuto.Rendszam = seged[0];
                    egyAuto.Tipus = seged[1];
                    egyAuto.Szin = seged[2];
                    egyAuto.Evjarat = Convert.ToInt32(seged[3]);

                    string arSzoveg = seged[4].Split(',')[0];   
                    arSzoveg = arSzoveg.Replace(" ", "");       
                    egyAuto.Ar = Convert.ToInt32(arSzoveg);

                    egyAuto.Hasznalo = seged[5];

                    autok.Add(egyAuto);
                }
                Console.WriteLine("Sikeres beolvasás!");
            }
            catch (Exception hiba)
            {
                Console.WriteLine("Hiba: " + hiba.Message);
            }
            Console.WriteLine($"\nÖsszes adat: {autok.Count}");

            Auto legdragabb = autok[0];
            foreach (var a in autok)
            {
                if (a.Ar > legdragabb.Ar)
                {
                    legdragabb = a;
                }
            }

            Console.WriteLine("\nLegdrágább autó:");
            Console.WriteLine($"{legdragabb.Rendszam}, {legdragabb.Tipus}, {legdragabb.Szin}, {legdragabb.Evjarat}, {legdragabb.Ar}, {legdragabb.Hasznalo}");

            Console.ReadKey();
        }
    }
}

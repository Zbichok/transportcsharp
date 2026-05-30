using System;
using System.Collections.Generic;
using transportcsharp;

class Program
{
    static void Main()
    {
        List<ISoiduk> soidukid = new List<ISoiduk>();

        while (true)
        {
            Console.WriteLine("\n1 - Auto");
            Console.WriteLine("2 - Jalgratas");
            Console.WriteLine("3 - Buss");
            Console.WriteLine("4 - Elektritõukeratas");
            Console.WriteLine("0 - Lõpeta");

            Console.Write("Valik: ");

            int valik;
            while (!int.TryParse(Console.ReadLine(), out valik))
            {
                Console.Write("Sisesta number: ");
            }

            if (valik == 0)
                break;

            switch (valik)
            {
                case 1:
                    Console.Write("Kütusekulu (l/100km): ");
                    double akulu = LoeDouble();

                    Console.Write("Vahemaa (km): ");
                    double avahemaa = LoeDouble();

                    soidukid.Add(new Auto(akulu, avahemaa));
                    break;

                case 2:
                    Console.Write("Vahemaa (km): ");
                    double jvahemaa = LoeDouble();

                    soidukid.Add(new Jalgratas(jvahemaa));
                    break;

                case 3:
                    Console.Write("Kütusekulu (l/100km): ");
                    double bkulu = LoeDouble();

                    Console.Write("Vahemaa (km): ");
                    double bvahemaa = LoeDouble();

                    Console.Write("Reisijate arv: ");
                    int reisijad = LoeInt();

                    soidukid.Add(new Buss(bkulu, bvahemaa, reisijad));
                    break;

                case 4:
                    Console.Write("Elektrikulu km kohta: ");
                    double ekulu = LoeDouble();

                    Console.Write("Vahemaa (km): ");
                    double evahemaa = LoeDouble();

                    soidukid.Add(new Elektritoukeratas(ekulu, evahemaa));
                    break;

                default:
                    Console.WriteLine("Vale valik!");
                    break;
            }
        }

        Console.WriteLine("\n--- Sõidukite info ---");

        double kogukulu = 0;

        foreach (ISoiduk s in soidukid)
        {
            Console.WriteLine(s);
            kogukulu += s.ArvutaKulu();
        }

        Console.WriteLine($"\nKogu kulu: {kogukulu:F2}");
    }

    static double LoeDouble()
    {
        double arv;

        while (!double.TryParse(Console.ReadLine(), out arv))
        {
            Console.Write("Vigane sisend! Proovi uuesti: ");
        }

        return arv;
    }

    static int LoeInt()
    {
        int arv;

        while (!int.TryParse(Console.ReadLine(), out arv))
        {
            Console.Write("Vigane sisend! Proovi uuesti: ");
        }

        return arv;
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace transportcsharp
{
    public class Buss : ISoiduk
    {
        public double Kutusekulu100km { get; set; }
        public double Vahemaa { get; set; }
        public int Reisijad { get; set; }

        public Buss(double kutusekulu100km, double vahemaa, int reisijad)
        {
            Kutusekulu100km = kutusekulu100km;
            Vahemaa = vahemaa;
            Reisijad = reisijad;
        }

        public double ArvutaKulu()
        {
            double kogukulu = (Kutusekulu100km / 100) * Vahemaa;
            return kogukulu / Reisijad;
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public override string ToString()
        {
            return $"Buss | Vahemaa: {Vahemaa} km | Kulu reisija kohta: {ArvutaKulu():F2} l";
        }
    }
}

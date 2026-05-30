using System;
using System.Collections.Generic;
using System.Text;

namespace transportcsharp
{
    public class Auto : ISoiduk
    {
        public double Kutusekulu100km { get; set; }
        public double Vahemaa { get; set; }

        public Auto(double kutusekulu100km, double vahemaa)
        {
            Kutusekulu100km = kutusekulu100km;
            Vahemaa = vahemaa;
        }

        public double ArvutaKulu()
        {
            return (Kutusekulu100km / 100) * Vahemaa;
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public override string ToString()
        {
            return $"Auto | Vahemaa: {Vahemaa} km | Kulu: {ArvutaKulu():F2} l";
        }
    }
}

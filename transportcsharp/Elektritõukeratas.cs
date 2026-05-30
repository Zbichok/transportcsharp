using System;
using System.Collections.Generic;
using System.Text;

namespace transportcsharp
{
    public class Elektritoukeratas : ISoiduk
    {
        public double ElektrikuluKm { get; set; }
        public double Vahemaa { get; set; }

        public Elektritoukeratas(double elektrikuluKm, double vahemaa)
        {
            ElektrikuluKm = elektrikuluKm;
            Vahemaa = vahemaa;
        }

        public double ArvutaKulu()
        {
            return ElektrikuluKm * Vahemaa;
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public override string ToString()
        {
            return $"Elektritõukeratas | Vahemaa: {Vahemaa} km | Elektrikulu: {ArvutaKulu():F2}";
        }
    }
}

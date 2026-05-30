using System;
using System.Collections.Generic;
using System.Text;

namespace transportcsharp
{
    public class Jalgratas : ISoiduk
    {
        public double Vahemaa { get; set; }

        public Jalgratas(double vahemaa)
        {
            Vahemaa = vahemaa;
        }

        public double ArvutaKulu()
        {
            return 0;
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public override string ToString()
        {
            return $"Jalgratas | Vahemaa: {Vahemaa} km | Kulu: 0";
        }
    }
}

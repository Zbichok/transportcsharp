using System;
using System.Collections.Generic;
using System.Text;

namespace transportcsharp
{
    // Liides kõikidele sõidukitele
    public interface ISoiduk
    {
        double ArvutaKulu();
        double ArvutaVahemaa();
    }
}

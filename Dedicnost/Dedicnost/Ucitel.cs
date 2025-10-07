using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dedicnost
{
    internal class Ucitel : Osoba
    {
        
        public Ucitel(string jmeno)
        {
            Jmeno = jmeno;
        }

        public void OpravTest()
        {
            Console.WriteLine("Opravuju test");
        }

    }
}

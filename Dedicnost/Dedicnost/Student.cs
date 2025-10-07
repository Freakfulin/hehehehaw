using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dedicnost
{
    internal class Student : Osoba
    {
       

      
        public Student(string jmeno)
        {
            Jmeno = jmeno;
        }

        public void NapisTest()
        {
            Console.WriteLine("Pisu test");
        }
        public void PredstavSe()
        {
            Console.WriteLine($"Jmenuju se {Jmeno}");
        }
    }
}

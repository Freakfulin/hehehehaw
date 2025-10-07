using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dedicnost
{
    internal class Osoba
    {
        private string jmeno;
        public string Jmeno { get => jmeno; set => jmeno = value; }
        public void Pozdrav()
        {
            Console.WriteLine("cus brasko " + this.Jmeno);
        }
    }
}

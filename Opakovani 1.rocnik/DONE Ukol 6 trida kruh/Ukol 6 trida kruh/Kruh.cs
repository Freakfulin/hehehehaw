using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ukol_6_trida_kruh
{
    internal class Kruh
    {
        private double polomer;

        public double Polomer
        {
            get { return polomer; }
            set { polomer = value; }  
        }

        public Kruh(double polomer) 
        { 
            this.polomer = polomer;
        }

        public double VypocitejObvod(double polomer)
        {
            return polomer * 2 * Math.PI;
        }
        public double VypocitejObsah(double polomer)
        {
            return (polomer * polomer) * Math.PI;
        }
    }
}

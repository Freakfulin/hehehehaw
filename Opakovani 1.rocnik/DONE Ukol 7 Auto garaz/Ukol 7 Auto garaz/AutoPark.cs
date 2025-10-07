using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ukol_7_Auto_garaz
{
    internal class AutoPark
    {
        private List<Auto> auta = new List<Auto>();
        
        public List<Auto> Auta
        {
            get { return auta; }
            set { auta = value; }
        }

        public AutoPark()
        {

        }

        public void PridejVozidlo(string znacka, string model, int rokVyroby, int najeteKilometry)
        {
            auta.Add(new Auto(znacka, model, rokVyroby, najeteKilometry));
        }
        public void OdeberVozidlo(string znacka, string model)
        {
            for(int i = 0; i < auta.Count; i++)
            {
                if (auta[i].Model == model && auta[i].Znacka == znacka)
                {
                    auta.Remove(auta[i]);
                }
            }
        }

        public void VypsaniVozidel()
        {
            foreach(Auto auto in auta)
            {
                Console.WriteLine($"{auto.Znacka} - {auto.Model} - {auto.RokVyroby} - {auto.NajeteKilometry}");
            }
        }
    }
}

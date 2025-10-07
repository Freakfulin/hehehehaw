using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ukol_10_Sprava_knihovny
{
    internal class Knihovna
    {
        private string nazevKnihovny;
        private List<Kniha> knihy;

        public Knihovna(string nazevKnihovny)
        {
            NazevKnihovny = nazevKnihovny;
        }
        public string NazevKnihovny
        {
            get { return nazevKnihovny; }
            set { nazevKnihovny = value; }
        }
        public List<Kniha> Knihy
        {
            get { return knihy; }
            set { knihy = value; }
        }

        public void PridejKnihu(string nazev, string autor, int rokVydani, int pocetStran)
        {
            Kniha novaKniha = new Kniha(nazev, autor, rokVydani, pocetStran);
            knihy.Add(novaKniha);
            Console.WriteLine("Kniha pridana");
        }

        public void OdeberKnihu(string nazev)
        {
            foreach(Kniha k in knihy)
            {
                if(k.Nazev == nazev)
                {
                    knihy.Remove(k);
                }
            }
            Console.WriteLine("Kniha odebrana");
        }
        public void VypisVsechnyKnihy()
        {
            foreach(Kniha k in knihy)
            {
                k.VypisInformaci();
            }
        }
        public void NajdiKnihuPodleNazvu(string nazev)
        {
            foreach (Kniha k in knihy)
            {
                if( k.Nazev == nazev)
                {
                    k.VypisInformaci();
                }
            }
        }
        public void VypisKnihyOdAutora(string autor)
        {
            foreach(Kniha k in knihy)
            {
                if(k.Autor == autor)
                {
                    k.VypisInformaci();
                }
            }
        }
    }
}

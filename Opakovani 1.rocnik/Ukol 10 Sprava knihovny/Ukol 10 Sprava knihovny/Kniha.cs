using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ukol_10_Sprava_knihovny
{
    internal class Kniha
    {
        private string nazev;
        private string autor;
        private int rokVydani;
        private int pocetStran;

        public Kniha(string nazev, string autor, int rokVydani, int pocetStran )
        {
            this.nazev = nazev;
            this.autor = autor;
            this.rokVydani = rokVydani;
            this.pocetStran = pocetStran;
        }
        public void VypisInformaci()
        {
            Console.WriteLine($"{Nazev} - {Autor} - {RokVydani} - {PocetStran}");
        }

        public string Nazev
        {
            get { return nazev; }
            set { nazev = value; }
        }
        public string Autor
        {
            get { return autor; }
            set { autor = value; }
        }
        public int RokVydani
        {
            get { return rokVydani; }
            set {  rokVydani = value; }
        }
        public int PocetStran
        {
            get { return pocetStran; }
            set{ pocetStran = value; }
        }
    }
}

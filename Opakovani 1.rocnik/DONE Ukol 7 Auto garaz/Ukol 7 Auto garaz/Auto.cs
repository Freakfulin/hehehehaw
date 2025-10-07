using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ukol_7_Auto_garaz
{
    internal class Auto
    {
        private string znacka;
        private string model;
        private int rokVyroby;
        private int najeteKilometry;

        public Auto(string znacka, string model, int rokVyroby, int najeteKilometry)
        {
            this.znacka = znacka;
            this.model = model;
            this.rokVyroby = rokVyroby;
            this.najeteKilometry = najeteKilometry;
        }
        public string Znacka
        {
            get { return znacka; }
            set { znacka = value; }
        }
        public string Model
        {
            get { return model; }
            set { model = value;}
        }
        public int RokVyroby
        {
            get { return rokVyroby; }
            set { rokVyroby = value; }
        }
        public int NajeteKilometry
        {
            get { return najeteKilometry; }
            set { najeteKilometry = value; }
        }
    }
}

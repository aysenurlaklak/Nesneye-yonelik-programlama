using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneYp
{
    internal class Fakulte:Universite
    {
        private string fakulteAd;
        private string kampusAd;

        public string FakulteAd
        {
            get { return fakulteAd; }
            set { fakulteAd = value; }

        }


        public string KampusAd
        {
            get { return kampusAd; }
            set { kampusAd = value; }
        }

        public Fakulte()
        {
            uniAd = "Süleyman Demirel Üniversitesi";
            sehirAd = "Isparta";
        }

    }
}

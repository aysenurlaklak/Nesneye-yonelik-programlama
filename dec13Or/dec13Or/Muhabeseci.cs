using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec13Or
{
    internal class Muhabeseci : Calisan
    {
        public int calistigiGun;
        public double ekUcret;

        public override void maasHesapla()
        {
            base.maasHesapla();
            ekUcret = (maas / 21) * calistigiGun;
            maas += ekUcret;
        }
    }
}

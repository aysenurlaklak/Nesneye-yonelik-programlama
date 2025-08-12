using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec13Or
{
    internal class Satisci:Calisan
    {
        public int satisMiktari;

        public override void maasHesapla()
        {
            base.maasHesapla();
            maas = maas + (satisMiktari / 10);
        }

    }
}

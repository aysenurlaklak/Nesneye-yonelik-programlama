using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poliOrn1
{
    public class Ekmek:URUN
    {
        public string EkmekTuru { get; set; }
        public int Gramaj { get; set; }

        public override double kdvUygula() //daha önceki değerleri dikkate alma demek
        {
            return Fiyat*1.01;
        }

        public Ekmek(string ad,double fiyat,string ekmekturu,int gramaj)
        {
            urunadi = ad;
            Fiyat = fiyat;
            EkmekTuru = ekmekturu;
            Gramaj = gramaj;
        }
    }
}

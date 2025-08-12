using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneYp
{
    internal class Bolum:Fakulte
    {
        private string bolumAd;
        private int kurulusYil;

        public string BolumAd
        {
            get { return bolumAd; }
            set { bolumAd = value; }
        }

        public int KurulusYil
        {
            get { return kurulusYil; }
            set { kurulusYil = value; }
        }

        public Bolum() : base() //BURADA ÜST SINIFIN CONSTRUCTORINDAKİ PARAMETRELERİ (sehirad,uniad gibi) kullanabilmek için base anahtar sözcüğünü kullandık.
        {
            Console.WriteLine("Şehir Adı: " + sehirAd);
            Console.WriteLine("Üniversite Adı: " + uniAd);
        }
        //BASE ANAHTAR SÖZCÜĞÜNÜN BİR BAŞKA KULLANIMI İSE ÖRNEĞİN ÜST SINIFTAKİ METOT PARAMETRELİ DOLAYISIYLA PARAMETRE ALMADAN ÇALIŞMICAK. ONDAN DOLAYI BASE KULLANARAK PARAMETRE VERİLEBİLİR.

    }
}

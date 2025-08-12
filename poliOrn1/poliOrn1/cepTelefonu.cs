using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poliOrn1
{
    public class cepTelefonu:URUN
    {
        public string Ozellikler { get; set; }
        public string Marka { get; set; }

        public cepTelefonu(string ad,double fiyat,string marka)
        {
            urunadi = ad;
            Fiyat = fiyat;
            Marka = marka;
        }
    }
}

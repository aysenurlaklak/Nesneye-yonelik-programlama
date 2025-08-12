using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poliOrn1
{
   public class URUN
    {
        public String urunadi { get; set; }
        public double Fiyat { get; set; }
        public virtual double kdvUygula() //burada sanal metot oluşturuldu.
        {
            return Fiyat * 1.08;
        }

        public URUN() 
        { 

        }
        public URUN(string ad, double fiyat)
        {
            urunadi = ad;
            Fiyat = fiyat;

        }

    }
}

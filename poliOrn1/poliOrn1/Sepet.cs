using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poliOrn1
{
    public class Sepet
    {
        private List<URUN> urunler = new List<URUN>();
        public double toplamTutar()
        {
            double toplamFiyat = 0;
            foreach(URUN item in urunler)
            {
                toplamFiyat += item.kdvUygula();
            }
            return toplamFiyat;
        }
        public void UrunEkle(URUN yeniurun)
        {
            urunler.Add(yeniurun);

        }
    }
}

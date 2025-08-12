using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static vizeHazırlık.Bisiklet1;

namespace vizeHazırlık
{
    public class Test
    {
        public void BisikletBilgisi()
        {
            // Bisiklet sınıfından nesne oluşturuyoruz
            Bisiklet bisiklet = new Bisiklet();

            // Public özellikler aracılığıyla alanlara erişim
            bisiklet.Hiz = 20;           // hız değerini ayarlama
            bisiklet.Model = "Dağ Bisikleti"; // model değerini ayarlama
            bisiklet.Vites = 18;         // vites değerini ayarlama

            // Bilgileri ekrana yazdırma
            Console.WriteLine("Bisiklet Hızı: " + bisiklet.Hiz);
            Console.WriteLine("Bisiklet Modeli: " + bisiklet.Model);
            Console.WriteLine("Bisiklet Vitesi: " + bisiklet.Vites);
        }
    }
}

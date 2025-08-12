using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static vizeHazırlık.Bisiklet1;

namespace vizeHazırlık
{
    internal class Bisiklet1
    {
        // Bisiklet sınıfı tanımlanıyor
        public class Bisiklet
        {
            // Varsayılan olarak private olan alanlar
            int hiz;       // hız
            string model;  // model
            int vites;     // vites

            // Erişim için public özellikler tanımlanıyor
            public int Hiz
            {
                get { return hiz; }     // hiz değerini döndürür
                set { hiz = value; }    // hiz değerini ayarlar
            }

            public string Model
            {
                get { return model; }
                set { model = value; }
            }

            public int Vites
            {
                get { return vites; }
                set { vites = value; }
            }
        }

    }
}

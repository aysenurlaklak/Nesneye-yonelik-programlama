using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27_3
{
    internal class Oracle : Idb {
        public string orad;
        public string orsifre;
        int secim = 0;

        public Oracle(string kadi, string ksifre)
        {
            orad = kadi;
            orsifre = ksifre;
            girisYap();

        }


        public void ekle()
        {
            Console.WriteLine("oracle ekleme basarili");
        }

        public void girisYap()
        {
            if (orad == "ali" && orsifre == "1234")
            {
                Console.WriteLine("1-ekle\n2-sil\n3-guncelle\n");
                secim = int.Parse(Console.ReadLine());
                switch (secim)
                {
                    case 1:
                        ekle();
                        break;
                    case 2:
                        sil();
                        break;
                    case 3:
                        guncelle();
                        break;
                    default:
                        Console.WriteLine("gecersiz secim yaptiniz");
                        break;
                }
            }
            else
            {
                Console.WriteLine("sifre yanlis");
            }
        }

        public void guncelle()
        {
            Console.WriteLine("oracle guncelleme basarili");
        }

        public void sil()
        {
            Console.WriteLine("oracle silme basarili");
        }
    }
}

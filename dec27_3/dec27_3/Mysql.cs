using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27_3
{
    internal class Mysql : Idb
    {
        int secim=0;
        public string myAd;
        public string mySifre;
        //kurucu metot

        public  Mysql(string kullaniciAdi,string kSifre) {
            myAd = kullaniciAdi;
            mySifre = kSifre;
            girisYap();

        }
        public void ekle()
        {
            Console.WriteLine("mysql ekleme basarili");
        }

        public void girisYap()
        {
            if (myAd == "aysenur" && mySifre == "123")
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
            Console.WriteLine("mysql guncelleme basarili");
        }

        public void sil()
        {
            Console.WriteLine("mysql silme basarili");
        }
    }
}

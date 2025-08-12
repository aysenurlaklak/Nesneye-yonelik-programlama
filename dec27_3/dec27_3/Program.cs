using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string kullaniciAd;
            string kullaniciSifre;
            int secim;

            Console.WriteLine("1-mysql\n2-oracle\nseciminiz:");
            secim = int.Parse(Console.ReadLine());
            switch (secim)
            {
                case 1:
                    Console.WriteLine("kullanici adi:");
                    kullaniciAd = Console.ReadLine();
                    Console.WriteLine("kullanici sifre:");
                    kullaniciSifre = Console.ReadLine();
                    Mysql my = new Mysql(kullaniciAd, kullaniciSifre);
                    break;
                case 2:
                    Console.WriteLine("kullanici adi:");
                    kullaniciAd = Console.ReadLine();
                    Console.WriteLine("kullanici sifre:");
                    kullaniciSifre = Console.ReadLine();
                    Oracle or = new Oracle(kullaniciAd, kullaniciSifre);
                    break;
                default:
                    break;

            }
        }
    }
}

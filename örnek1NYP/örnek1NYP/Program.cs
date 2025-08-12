using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace örnek1NYP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ogrenci Ogrenci = new ogrenci();
            Console.WriteLine("ogrenci numaranizi girin:");
            Ogrenci.OgrNo = Console.ReadLine();

            Console.WriteLine("Adiniz:");
            Ogrenci.Ad = Console.ReadLine();

            Console.WriteLine("Soyadiniz:");
            Ogrenci.Soyad = Console.ReadLine();

            Console.WriteLine("Ogrenci Bilgileri: ");
            Console.WriteLine(Ogrenci.Ad);
            Console.WriteLine(Ogrenci.Soyad);
            Console.WriteLine("ogrenci numarasina gore Sinifiniz: "+Ogrenci.Sinif);


            Console.WriteLine("*************** şimdi bir deneme yapacağım: ***********");
            ogrenci yeniOgrenciNesnesi = new ogrenci();
            Console.WriteLine("ogrenci numaranizi girin:");
            yeniOgrenciNesnesi.OgrNo = Console.ReadLine();

            Console.WriteLine("Adiniz:");
            yeniOgrenciNesnesi.Ad = Console.ReadLine();

            Console.WriteLine("Soyadiniz:");
            yeniOgrenciNesnesi.Soyad = Console.ReadLine();

            Console.WriteLine("Ogrenci Bilgileri: ");
            Console.WriteLine(yeniOgrenciNesnesi.Ad);
            Console.WriteLine(yeniOgrenciNesnesi.Soyad);
            Console.WriteLine("ogrenci numarasina gore Sinifiniz: " + yeniOgrenciNesnesi.Sinif);









        }
    }
}

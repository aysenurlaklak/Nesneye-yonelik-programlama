using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.Write("Kaç kitap eklemek istiyorsunuz? ");
            int kitapSayisi = int.Parse(Console.ReadLine());
            konu[] kitaplar = new konu[kitapSayisi];

            for (int i = 0; i < kitapSayisi; i++)
            {
                Console.WriteLine($"\nKitap {i + 1}:");
                kitaplar[i] = new konu();
            }

            Console.WriteLine("\nKitapların bilgileri:");
            foreach (var kitap in kitaplar)
            {
                Console.WriteLine($"Kitap Adı: {kitap.KitapAdi}, Yazar: {kitap.YazarAdi}, Kitap No: {kitap.KitapNo}");
                Console.WriteLine($"Tür: {kitap.Tur}, Konu: {kitap.KonuBilgisi}");
                int hangiraf = int.Parse(kitap.KitapNo.Substring(1,1));
                Console.WriteLine($"Bu kitabın yeri {kitap.Tur} bölümünde {hangiraf}. rafta olacaktır.");
                Console.WriteLine("-------------------");
            }
        }
    }
}

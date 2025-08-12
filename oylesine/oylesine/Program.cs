using NesneOdevi;
using System;

namespace NesneOdevi
{
    // Kitap sınıfı: Temel sınıf
    internal class Kitap
    {
        protected string kitapAdi;
        protected string yazarAdi;
        protected string kitapNo;

        public Kitap()
        {
            Console.Write("Lütfen kitabın adını yazınız: ");
            kitapAdi = Console.ReadLine();

            Console.Write("Lütfen kitabın yazarını yazınız: ");
            yazarAdi = Console.ReadLine();
        }

        public virtual void Yazdir()
        {
            Console.WriteLine($"Kitap Adı: {kitapAdi}, Yazar: {yazarAdi}, Kitap No: {kitapNo}");
        }
    }

    // Kategori sınıfı: Kitap sınıfından türetilir
    internal class Kategori : Kitap
    {
        protected string tur;
        private static string[] roman = new string[100];
        private static string[] hikaye = new string[100];
        private static string[] biyografi = new string[100];
        private static string[] siir = new string[100];
        private static string[] ansiklopedi = new string[100];

        public Kategori() : base()
        {
            Console.WriteLine("Tür seçenekleri: roman, hikaye, biyografi, siir, ansiklopedi");
            Console.Write("Lütfen kitabın türünü yazınız: ");
            tur = Console.ReadLine()?.ToLower();

            int index = -1;
            switch (tur)
            {
                case "roman":
                    index = EkleDiziye(roman);
                    break;
                case "hikaye":
                    index = EkleDiziye(hikaye);
                    break;
                case "biyografi":
                    index = EkleDiziye(biyografi);
                    break;
                case "siir":
                    index = EkleDiziye(siir);
                    break;
                case "ansiklopedi":
                    index = EkleDiziye(ansiklopedi);
                    break;
                default:
                    Console.WriteLine("Geçersiz tür girdiniz.");
                    break;
            }

            if (index != -1)
            {
                // Kitap numarası oluşturuluyor
                kitapNo = $"{tur[0]}{new Random().Next(1, 11)}{index + 1}";
            }
        }

        private int EkleDiziye(string[] dizi)
        {
            for (int i = 0; i < dizi.Length; i++)
            {
                if (string.IsNullOrEmpty(dizi[i]))
                {
                    dizi[i] = kitapAdi;
                    return i;
                }
            }
            Console.WriteLine("Dizi dolu!");
            return -1;
        }
    }

    // Konu sınıfı: Kategori sınıfından türetilir
    internal class Konu : Kategori
    {
        private string konu;

        public Konu() : base()
        {
            Console.Write("Lütfen kitabın konusunu yazınız: ");
            konu = Console.ReadLine();
        }

        public override void Yazdir()
        {
            base.Yazdir();
            Console.WriteLine($"Tür: {tur}, Konu: {konu}");
        }
    }

    // Ana program
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Kaç kitap eklemek istiyorsunuz? ");
            int kitapSayisi = int.Parse(Console.ReadLine());
            Konu[] kitaplar = new Konu[kitapSayisi];

            for (int i = 0; i < kitapSayisi; i++)
            {
                Console.WriteLine($"\nKitap {i + 1}:");
                kitaplar[i] = new Konu();
            }

            Console.WriteLine("\nKitapların bilgileri:");
            foreach (var kitap in kitaplar)
            {
                kitap.Yazdir();
                Console.WriteLine("-------------------");
            }
        }
    }
}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    internal class kitap
    {
        protected string kitapAdi;
        protected string yazarAdi;
        protected string kitapNo;

        public kitap()
        {
            Console.Write("Lütfen kitabın adını yazınız: ");
            kitapAdi = Console.ReadLine();

            Console.Write("Lütfen kitabın yazarını yazınız: ");
            yazarAdi = Console.ReadLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    internal class kategori : kitap
    {
        protected string tur;
        private static string[] roman = new string[100];
        private static string[] hikaye = new string[100];
        private static string[] biyografi = new string[100];
        private static string[] siir = new string[100];
        private static string[] ansiklopedi = new string[100];

        public kategori() : base()
        {
            Console.WriteLine("Tür seçenekleri: roman, hikaye, biyografi, siir, ansiklopedi");
            Console.Write("Lütfen kitabın türünü yazınız: ");
            tur = Console.ReadLine()?.ToLower();

            int index = -1;
            switch (tur)
            {
                case "roman":
                    index = EkleDiziye(roman);
                    break;
                case "hikaye":
                    index = EkleDiziye(hikaye);
                    break;
                case "biyografi":
                    index = EkleDiziye(biyografi);
                    break;
                case "siir":
                    index = EkleDiziye(siir);
                    break;
                case "ansiklopedi":
                    index = EkleDiziye(ansiklopedi);
                    break;
                default:
                    Console.WriteLine("Geçersiz tür girdiniz.");
                    break;
            }

            if (index != -1)
            {
                // Kitap numarası 3 haneden oluşacak 1. hane türün ilk harfi örneğin romansa r,
                // 2.hane 1den 10a kadar rastgele bir sayı olacak, aynı zamanda bu bana raf numarasını verecek 
                // 3.hane ise dizinin indeksinin bir fazlası şeklinde olacak.
                kitapNo = $"{tur[0]}{new Random().Next(1, 11)}{index + 1}";
            }
        }

        private int EkleDiziye(string[] dizi)
        {
            for (int i = 0; i < dizi.Length; i++)
            {
                if (string.IsNullOrEmpty(dizi[i]))
                {
                    dizi[i] = kitapAdi;
                    return i;
                }
            }
            Console.WriteLine("Dizi dolu!");
            return -1;
        }
    }



}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    internal class konu : kategori
    {
        private string Konu;

        public konu() : base()
        {
            Console.Write("Lütfen kitabın konusunu yazınız: ");
            Konu = Console.ReadLine();
        }

    }
}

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
                Console.WriteLine($"Kitap Adı: {kitapAdi}, Yazar: {yazarAdi}, Kitap No: {kitapNo}");
                Console.WriteLine($"Tür: {tur}, Konu: {konu}");
                Console.WriteLine("-------------------");
            }
        }
    }
}
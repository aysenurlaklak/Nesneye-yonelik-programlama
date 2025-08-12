using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    internal class kategori:kitap
    {
        protected string tur;

        public string Tur 
        {
            get { return tur; }
            set { tur = value; }
        }

        private static string[] roman = new string[100];
        private static string[] hikaye = new string[100];
        private static string[] biyografi = new string[100];
        private static string[] siir = new string[100];
        private static string[] ansiklopedi = new string[100];

        public kategori() : base()
        {
            Console.WriteLine("Tür seçenekleri: roman, hikaye, biyografi, siir, ansiklopedi");
            Console.Write("Lütfen kitabın türünü yazınız: ");
            tur = Console.ReadLine().ToLower();

            int index = -1;
            switch (tur)
            {
                case "roman":
                    index = DiziyeEkle(roman);
                    break;
                case "hikaye":
                    index = DiziyeEkle(hikaye);
                    break;
                case "biyografi":
                    index = DiziyeEkle(biyografi);
                    break;
                case "siir":
                    index = DiziyeEkle(siir);
                    break;
                case "ansiklopedi":
                    index = DiziyeEkle(ansiklopedi);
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

        private int DiziyeEkle(string[] dizi)
        {
            for (int i = 0; i < dizi.Length; i++)
            {
                if (string.IsNullOrEmpty(dizi[i]))
                {
                    dizi[i] = kitapAdi;
                    return i;
                }
            }
            Console.WriteLine("Bu tür için kapasite dolu!");
            return -1;
        }
    }

   

}


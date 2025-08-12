using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace udemyCalismasi //klasör adı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Console.WriteLine("aysenur");
            //MUTLAKA DEĞİŞKENE İLK DEĞER ATAMASI YAPILMASI GEREKİYOR.
            //READLINE KULLANICIDAN GİRDİ ALDIRIYOR.
            String ad,soyad;
            Console.Write("ADINIZ:");
            ad= Console.ReadLine();
            Console.Write("SOYADINIZ:");
            soyad = Console.ReadLine();

            Console.WriteLine("{0}{1}{2}",ad," ", soyad);

            *****************VERİ TÜRLERİ *********************************************************

            //float bir değişken tanımlarken mutlaka sonunda F ya da f olmalı. yoksa double gibi anlaşılır.

            //decimal tanımlaması yapılırken de ondalık sayı tanımlanırsa mutlaka M olacak.

            //konsoldan girilen değerler string olarak algılanır o yüzden int double dönüştürmesi gibi dönüştürmeler yapılmalıdır.
            //konsola yazdırılırken de aynı şekilde dönüştürme yapılmalı.

            
            //*****************DOUBLE KULLANIMI:
            double fiyat, kdv, toplam;
            Console.Write("ürünün KDV'siz fiyatını girin:");
            fiyat = Convert.ToDouble(Console.ReadLine());
            kdv = fiyat * 18 / 100;
            toplam = fiyat + kdv;
            Console.WriteLine("KDV'li fiyat:" + toplam.ToString()); //Tostring sadece double.

            //****************************FLOAT KULLANIMI:
            float fiyat, kdv, toplam;
            Console.Write("ürünün KDV'siz fiyatını girin:");
            fiyat = float.Parse(Console.ReadLine());
            kdv = fiyat * 18 / 100;
            toplam = fiyat + kdv;
            Console.WriteLine("KDV'li fiyat:" + toplam); //direkt yazılır. 




            // var şeklinde bir değişken tanımlaması yapıldığında C# onun hangi tipte veri olduğunu otomatik algılıyor fakat ilk önce bi değer ataması yapılması gerek.
            // karmaşık veri tiplerinde kullanmak işleri kolaylaştırır.
            var sayi = 10; // Derleyici, sayi değişkenini int olarak tanımlar
            Console.WriteLine(sayi.GetType()); // Çıktı: System.Int32


            var sayi; // HATA: 'var' türündeki yerel değişkene başlatılmadan erişilemez
            sayi = 5;      //--> bu bir yanlış kullanımdır. 

            */

            //******************* DECİMAL VERİ TÜRÜ 
            //Yüksek hassasiyet ve doğruluk gerektiren matematiksel hesaplamarda kullanılan bir veri türüdür.
            //özellikle büyük sayılarla çalışırken yüksek doğrulama sağlar.
            //finans bankacılık, bilimsel hesaplamalar mühendislik işlemlerinde kullanılır.
            /*
             Özellik           float	                    double	                    decimal
            Bit Boyutu          32 - bit                    64 - bit                    128 - bit
            Hassasiyet          7 basamak                   15 - 16 basamak             28 - 29 basamak
            Kullanım Alanı      Bilimsel hesaplamalar       Genel kullanım,             Finansal, 
                                (yaklaşık sonuç)            büyük sayılarla işlemler    hassas hesaplamalar
            Performans          Daha hızlı                  Orta hızda                  Daha yavaş(yüksek doğruluk nedeniyle)*/
            /*
            Console.WriteLine(decimal.Add(5.1M, 5.3M));//TOPLAMA
            Console.WriteLine(decimal.Subtract(7.0M, 8.3M));//ÇIKARMA
            Console.WriteLine(decimal.Multiply(9.1M, 5.8M));//ÇARPMA
            Console.WriteLine(decimal.Divide(6.1M, 2.3M));//BÖLME
            Console.WriteLine(decimal.Remainder(5.1M, 5.3M));//KALAN
            Console.WriteLine(decimal.Truncate(4.6M));//TAM SAYI DEĞERİ
            Console.WriteLine(decimal.Negate(5.1M));//POZİTİFTEN NEGATİFE
            Console.WriteLine(decimal.Negate(-5.1M));//NEGATİFTEN POZİTİFE








            //byte 0 ile 255'e kadar değer alır.
            //sbyte -128'den 127'ye kadar değer alır. 



            //************ OPERATÖRLER ************************


            //SAYAÇ OLUŞTURMA:
            for (int d = 0; d < 60; d++)
            {
                for (int s = 0; s < 60; s++)
                {
                    for (int sl = 0; sl<= 99; sl++)
                    {
                        if (Console.KeyAvailable) { break; } //tuşa basıldığı zaman bırakıyor.
                        Console.WriteLine("{0}:{1}:{2}", d, s, sl);
                        System.Threading.Thread.Sleep(10);
                        Console.Clear(); //konsolu temizler.

                    }
                }

            }
             // GİRİLEN SAYILARDAN EN KÜÇÜĞÜ VE EN BÜYÜĞÜNÜ BULDURMA:
            int eks=0, ebs=0,sayi;
            for(int i = 1; i <= 5; i++)
            {
                Console.Write("{0}. sayıyı giriniz: ", i);
                sayi = Convert.ToInt32(Console.ReadLine());
                if (i == 1)
                {
                    eks = sayi;
                    ebs = sayi;
                }
                if (sayi < eks)
                {
                    eks = sayi;
                    
                }
                if (sayi > ebs)
                {
                    ebs = sayi;
                }
                    
            }
            Console.WriteLine("en küçük sayı: {0}", eks);
            Console.WriteLine("en büyüksayı:{0}", ebs);


             // SWITCH CASE ÖRNEĞİ:

            int sayi;
            Console.WriteLine("1 ile 7 arasında bir sayı giriniz:");
            sayi = Convert.ToInt32(Console.ReadLine());
            switch (sayi)
            {
                case 1:Console.WriteLine("pazartesi"); break;
                case 2: Console.WriteLine("salı"); break;
                case 3: Console.WriteLine("çarşamba"); break;
                case 4: Console.WriteLine("perşembe"); break;
                case 5: Console.WriteLine("cuma"); break;
                case 6: Console.WriteLine("cumartesi"); break;
                case 7: Console.WriteLine("pazar"); break;

            }
            */

            //SAYI TAHMİN OYUNU:

            int sayi = 0;
            int tahminHakkı = 5;
            int tahminEdilecekSayi;
            Random rnd = new Random();
            tahminEdilecekSayi = rnd.Next(1, 5);

            while (tahminHakkı <= 5 && tahminHakkı>0)
            {
                Console.WriteLine("sayi giriniz:");
                sayi = Convert.ToInt32(Console.ReadLine());
                if (tahminEdilecekSayi == sayi)
                {
                    Console.WriteLine("Tebrikler.Doğru tahmin ettiniz.");
                    break;
                }
                else if (tahminEdilecekSayi != sayi)
                {
                    Console.WriteLine("Üzgünüm bilemediniz.");

                }
                tahminHakkı--;
                Console.WriteLine("kalan hakkınız: {0}", tahminHakkı);
            
            }


            






























            Console.ReadKey(); //BUNU YAZMAZSAK TERMİNAL EKRANI DİREKT KAPANIYOR...
        }
        
    }
}

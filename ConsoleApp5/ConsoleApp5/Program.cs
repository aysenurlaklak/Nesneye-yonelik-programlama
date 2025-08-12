using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* string ad = "";
             String soyad = "";
             int not1 = 0;
             int not2 = 0;
             double ortalama = 0;
             Console.WriteLine("adiniz: ");
             ad = Console.Readline();
             Console.WriteLine("soyadiniz: ");
             soyad = Console.Readline();

            //ortalama hesaplamasi yapılarak da yapılabilir.
            double ortalama=0;
            Console.WriteLine("ortalamanizi girin:");
            ortalama = double.Parse(Console.ReadLine());
            if (ortalama >= 50)
            {
                Console.WriteLine("Bu dersi basariyla gectiniz.");
            }
            else {
                Console.WriteLine("Bu dersten kaldiniz.");
            }

             //tek mi çift mi uygulaması yapıldı.......
            int sayi =0;
            Console.WriteLine("lutfen bir sayi giriniz: ");
            sayi = int.Parse(Console.ReadLine());
            if (sayi > 0)
            {
                if (sayi % 2 == 0)
                {
                    Console.WriteLine("girdiginiz sayi cifttir.");

                }
                else
                {
                    Console.WriteLine("girdiginiz sayi tektir.");
                }

            }
            else
            {
                Console.WriteLine("lutfen pozitif bir sayi giriniz.");
            }
            


            //DÖNGÜLER İŞLENDİ...............


            int toplam = 0;
            for (int i = 1; i <= 5; i++)
            {
                if (i % 2 == 0)
                {
                    toplam += i;
                }
            }
            Console.WriteLine(toplam);

            for (int i = 5; i <= 100; i += 5)
            {
                Console.WriteLine(i);
            }

            // iç içe if kullanarak dikdörtgen ve karenin alan veya çevresinin hesaplanması:

            int a, b, cevre, alan, secim1, secim2;
            Console.WriteLine("1-KARE");
            Console.WriteLine("2-DİKDÖRTGEN");
            Console.Write("seciminiz:(1/2): ");
            

            secim1 = int.Parse(Console.ReadLine());

            if (secim1 == 1)
            {
                Console.Write("1-çevre 2-alan:(1/2): ");
                secim2 = int.Parse(Console.ReadLine());

                Console.Write("Karenin kenar uzunluğunu giriniz:");
                a = Convert.ToInt32(Console.ReadLine());
                if (secim2 == 1)
                {
                    
                    cevre = 4 * a;
                    Console.Write("karenin çevre uzunluğu:"+cevre);
                }
                else
                {
                    alan = a * a;
                    Console.Write("karenin alanı:" + alan);
                }


            }
            else
            {
                Console.Write("1-çevre 2-alan:(1/2): ");
                secim2 = int.Parse(Console.ReadLine());

                Console.WriteLine("Dikdörtgenin kenar uzunluklarını giriniz:");
                a = Convert.ToInt32(Console.ReadLine());
                b = Convert.ToInt32(Console.ReadLine());

                if(secim2==1)
                {
                    cevre = (a + b) * 2;
                    Console.Write("dikdörtgenin çevresi: " + cevre);
        
                }
                else
                {
                    alan = a * b;
                    Console.Write("dikdörtgenin alanı: " + alan);
                }
            


            //EKRANA 100 KERE "İSPARTA" YAZDIRAN KOD
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine("{0}. ISPARTA", i);
            }

              //KLAVYEDEN GİRİLEN SAYIDAN GERİYE DOĞRU 0'A KADAR YAZAN PROGRAM
            int sayi;
            Console.Write("lutfen bir sayi giriniz:");
            sayi = Convert.ToInt32(Console.ReadLine());

            while (sayi >=0)
            {
                Console.WriteLine(sayi);
                sayi--;
                
            }


            //0 İLE 100 ARASINDAKİ TEK SAYILARI TOPLAYARAK SONUCU EKRANDA GÖSTEREN PROGRAM
            int sayi=0, toplam = 0;
            while (sayi < 100)
            {
                if (sayi % 2 != 0)
                {
                    toplam += sayi;
                }
                sayi++;
                
            }
            Console.WriteLine(toplam);


            //0-10 ARASI RANDOM ATANAN BİR DEĞERİ KLAVYEDEN TAHMİN EDİLEREK KAÇINCI TAHMİNDE BULUNDUĞUNU GÖSTEREN PROGRAM
            Random rnd = new Random();
            int tahminEdilecekSayi = rnd.Next(0, 10);
            int girilecekSayi = 0;
            int i = 1;
            while(tahminEdilecekSayi != girilecekSayi)
            {
                Console.WriteLine("sayi gir: ");
                girilecekSayi = int.Parse(Console.ReadLine());
                if (girilecekSayi == tahminEdilecekSayi)
                {
                    Console.WriteLine("Tebrikler. Sayıyı {0}. seferde doğru tahmin ettiniz",i);
                    
                    break;
                    
                }
                
                else if (girilecekSayi != tahminEdilecekSayi)
                {

                    Console.WriteLine("üzgünüm sayıyı bilemediniz. lütfen tekrar deneyiniz.");
                    
                }
                i++;  
                

            }




               //sayı tahmin oyunu
            int tahminSayisi = 0;
            Random rnd = new Random();
            int tahminEdilecekSayi = rnd.Next(0, 3);
            int sayi = 1;
            
            while (tahminSayisi < 5)
            {
                Console.WriteLine("1 ile 100 arasında bir sayı tahmin ediniz:");
                sayi = Convert.ToInt32(Console.ReadLine());
                if (tahminEdilecekSayi == sayi) 
                {
                    
                    Console.WriteLine("tebrik ederiz." +tahminSayisi+".sırada bildiniz");
                    break;
                }
                
                tahminSayisi++;

                if(tahminSayisi>=5)
                {
                    Console.WriteLine("oyunu kaybettiniz.tutulan sayi:" + tahminEdilecekSayi);
                }

            }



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



            //10 elemanlı bir dizinin elemanlarını klavyeden girin girilen değerleri 10 dan 1 e doğru sıralanacak şekilde ekrana yazdırın.
            int[] dizi  = new int[10];
            for(int i = 0; i <= 9; i++)
            {
                Console.WriteLine("sayi giriniz:");
                dizi[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("oluşturulan dizi:");

            for (int i = 9; i >= 0; i--)
            {
                
                Console.WriteLine("{0}", dizi[i]);
            }



             //10 elemanlı bir dizinin elemanlarını klavyeden girin. girilen sayıların ortalamasını ekrana yazdırın.
            int[] dizi = new int[10];
            int toplam = 0;
            double ortalama =0;

            for(int i = 0; i <= 9; i++)
            {
                Console.WriteLine("sayı girin: ");
                dizi[i] = int.Parse(Console.ReadLine());
                toplam += dizi[i];
            }
            ortalama = toplam / 10;
            Console.WriteLine("dizinin elemanlarının ortalaması: "+ortalama);



            
            //10 elemanlı bir dizinin elemanlarını klavyeden girin.dizideki en büyük ve en küçük elemanları ekrana yazdırın.
            int[] dizi = new int[10];
            
            for (int i = 0; i <= 9; i++)
            {
                Console.WriteLine("sayi giriniz:");
                dizi[i] = int.Parse(Console.ReadLine());

               
            }
            int eb = dizi[0];
            int ek = dizi[0];
            for(int i = 0; i <= 9; i++) 
            {
                if (dizi[i] > eb)
                {
                    eb = dizi[i];
                }
                if (dizi[i] < ek)
                {
                    ek = dizi[i];
                }
            }
            
            Console.WriteLine("en küçük:" + ek);
            Console.WriteLine("en büyük:" + eb);

            */










































            Console.ReadKey();


        }






















     
    }
}


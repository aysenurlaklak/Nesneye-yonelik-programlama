using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace vizeHazırlık
{
    internal class Program
    {
        
       // kenar uzunlukları girilen dikdörtgenin alanını hesaplayan metot yazılması:
        private static void Hesapla()
        {
            Console.Write("1. kenari girin: ");
            int k1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("2. kenari girin: ");
            int k2 = Convert.ToInt32(Console.ReadLine());
            int alan = k1 * k2;
            Console.WriteLine("alan= {0}", alan);
        }
        static void Main(string[] args)
        {
            /* // Test sınıfından bir nesne oluşturuyoruz
             Test test = new Test();

             // BisikletBilgisi metodunu çağırıyoruz
             test.BisikletBilgisi();

             // Programın kapanmaması için bir tuşa basılmasını bekleyelim*/

            /*daire d = new daire(5, "kırmızı");
            daire a = new daire();
            daire b = new daire(10);*/
            Hesapla();

            
            Console.ReadKey();
        }
    }
}

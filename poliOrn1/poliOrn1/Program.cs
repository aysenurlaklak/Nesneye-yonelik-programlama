using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//şimdi ben classları oluşturdum kalıtım vs verdim fakat her bir ürün için farklı kdv değeri hesaplatacağım
//işte burada kdv değerindeki bu değişikliği yapabilmek adına polimorfizm kullanılacaktır.
//çok biçimlilik sanal metotlar ile gerçekleştiriliyor.
//
namespace poliOrn1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sepet oluştur
            Sepet sepet = new Sepet();

            // Ürünleri oluştur
            Tekstil tekstilUrunu = new Tekstil("Kot Pantolon", 200, "Pamuk", 32);
            cepTelefonu telefonUrunu = new cepTelefonu("Akıllı Telefon", 5000, "MarkaX");
            Ekmek ekmekUrunu = new Ekmek("Tam Buğday Ekmeği", 10, "Tam Buğday", 500);

            // Ürünleri sepete ekle
            sepet.UrunEkle(tekstilUrunu);
            sepet.UrunEkle(telefonUrunu);
            sepet.UrunEkle(ekmekUrunu);

            // Toplam tutarı hesapla ve göster
            double toplamFiyat = sepet.toplamTutar();
            Console.WriteLine("Sepetteki ürünlerin toplam fiyatı (KDV dahil): " + toplamFiyat);

            // Detaylı bilgi için ürünlerin KDV'li fiyatlarını ayrı ayrı yazdıralım
            Console.WriteLine("\nÜrünler ve KDV'li fiyatları:");
            Console.WriteLine($"- {tekstilUrunu.urunadi}: {tekstilUrunu.kdvUygula()} TL");
            Console.WriteLine($"- {telefonUrunu.urunadi}: {telefonUrunu.kdvUygula()} TL");
            Console.WriteLine($"- {ekmekUrunu.urunadi}: {ekmekUrunu.kdvUygula()} TL");

            // Konsol ekranını açık tut
            Console.WriteLine("\nDevam etmek için bir tuşa basın...");
            Console.ReadKey();
        }

    }
}


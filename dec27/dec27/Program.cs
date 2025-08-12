using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //İNTERFACE ARAYÜZ KALITIMIN İÇİNDE Bİ KONU. 
            //İNTERFACE OLUŞTURULAN ALT SINIFLARDA KULLANILMAK ZORUNDA BIRAKILIYOR
            // HERHANGİ BİR TANIMLAMA YOK, ERİŞİM BELİRLEYİCİ YOK.
            //İNTERFACEDE BİRDEN FAZLA ÜST SINIFTAN KALITIM ALINABİLİR.
            //BİRDEN FAZLA ÜST SINIFTAN KALITIM ALINIYORSA BUNLAR ALT SINIFTA BELİRTİLİRKEN BELLİ BİR SIRADA YAZILMALIDIR. İNTERFACELER EN SONA YAZILIR.
            //İNTERFACE OLAN KISIMDA SADECE METOT ADLARI YAZILACAK. BUNUN ALT SINIFINDA BU METOTLAR İMPLEMENT EDİLMEK ZORUNDADIR.
            //AYRICA İNTERFACE KISMINDA HERHANGİ BİR DEĞİŞKEN TANIMLANAMAZ. ERİŞİM BELİRLEYİCİ DE BULUNMAZ.

            ogretmen o = new ogretmen();
            mudur m = new mudur();
            satisci s = new satisci();

            Console.WriteLine("ogretmenim: "+o.calis());
            Console.WriteLine("mudurum: "+ m.calis());
            Console.WriteLine("satisciyim: "+ s.calis());

            Console.ReadKey();

            
            
            
        }
    }
}

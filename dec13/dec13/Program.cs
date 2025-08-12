using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace dec13
{
    internal class Program
    {
        public static void hayvanBilgisiGoster(Hayvan hayvan)
        {
            Console.WriteLine("hayvanin adi: {0}\n" + "hayvanin cinsi: {1}\n" + "cikardigi ses: {2}\n" ,hayvan.Ad, hayvan.Cins, hayvan.SesCikar());
            
        }
        static void Main(string[] args)
            //haftaya quiz olacak
        {
            //upcast-> üst sınıf referans alınarak alt sınıfta kullanma. Burada bişey daha var downcast olabilir bi araştır.
            //abstract kalıtımın alt dalı gibi düşünülüyor yani kalıtım kullanılacak
            //abstract sınıf ve metotlarda kullanılıyor.
            //abstract metotlarda sınırlama yani override yapmak zorunlu. virtualda bu zorunlu değildi override isteğe bağlıydı.
            //abstract metotta süslü parantez kullanmadan direkt"();" bu şekilde kapatılır.


            //upcast örneği : elektronikEsya e = new telefon(); --> üst sınıfın referansını al alt sınıfı türet
            //downcast örneği : telefon t = (telefon)e;

            Hayvan kopek = new Kopek();
            kopek.Ad = "karabas";
            kopek.Cins = "terrier";
            hayvanBilgisiGoster(kopek);

            Hayvan kedi = new Kedi();
            kedi.Ad = "pamuk";
            kedi.Cins = "tekir";
            hayvanBilgisiGoster(kedi);

            Console.ReadKey();



            
        }
    }
}

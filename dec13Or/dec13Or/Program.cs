using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec13Or
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calisan sc = new Standart(); //upcast yapıldı.
            sc.İsim = "cem cite";
            sc.maasHesapla();

            Muhabeseci m = new Muhabeseci();
            m.İsim = "efkan durmuş";
            m.calistigiGun = 3;
            m.maasHesapla();

            Satisci s = new Satisci();
            s.İsim = "akin candir";
            s.satisMiktari = 40000;
            s.maasHesapla();

            Console.WriteLine("standart calisan : {0}, maas:{1} ", sc.İsim, sc.maas);
            Console.WriteLine("muhasebeci:{0},maas:{1}", m.İsim, m.maas);
            Console.WriteLine("satisci:{0},maas:{1}", s.İsim, s.maas);

            Console.ReadKey();

        }
    }
}

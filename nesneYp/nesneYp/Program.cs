using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneYp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //base ve kalıtım kavramları işlendi
            //base üst sınıfa götürür


            string ad = "Ayşenur Laklak";

            Fakulte fkl1 = new Fakulte();
            fkl1.KampusAd = "Bati Kampus";
            fkl1.FakulteAd = "Muhendislik Fak";

            Bolum bl1 = new Bolum();
            bl1.BolumAd = "Bilgisayar Mühendisligi";
            bl1.KurulusYil = 2003;

            Console.WriteLine("Kampüs Adı: " + fkl1.KampusAd + 
                "\n" + "Fakülte Adı: " + fkl1.FakulteAd + "\n" + "Bölüm Adı: " + bl1.BolumAd + "\n" + "Kurulus Yılı: " 
                + bl1.KurulusYil);
            Console.WriteLine("Öğrenci Adı: " + ad);

        }
    }
}

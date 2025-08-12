using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ogretmen o = new ogretmen();
            mudur m = new mudur();
            satisci s = new satisci();

            o.isim = "Arda";
            m.isim = "Mehmet";
            s.isim = "Mahmut";

            Console.WriteLine("ogretmen " + o.isim + " " + o.calis());
            Console.WriteLine("mudur " + m.isim + " " + m.calis());
            Console.WriteLine("satisci " + s.isim + " " + s.calis());

            Console.ReadKey();
        }
    }
}

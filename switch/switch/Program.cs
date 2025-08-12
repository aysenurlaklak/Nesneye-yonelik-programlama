using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @switch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float sayi1, sayi2;
            string secim;
            Console.WriteLine("sayi1:");
            sayi1=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("sayi2:");
            sayi2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("islemler:");
            Console.WriteLine("-: cıkarma");
            Console.WriteLine("+: toplama");
            Console.WriteLine("*: carpma");
            Console.WriteLine("/: bolme");


            Console.WriteLine("islem seciniz:");
            secim=Console.ReadLine();
           
            switch (secim)
            {
                case "+": Console.WriteLine(sayi1 + sayi2) ; break;
                case "-": Console.WriteLine(sayi1 - sayi2); break;
                case "*": Console.WriteLine(sayi1 * sayi2); break;
                case "/": Console.WriteLine(sayi1 / sayi2); break;

            }
            Console.ReadKey();
                


        }
    }
}

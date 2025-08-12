using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace donguler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* for (int i = 5; i < 101; i += 5) { 
                 Console.WriteLine(i);
             }*/

            /*int toplam = 0;
            for(int i = 0; i < 61; i += 2)
            {
                toplam += i;
            }
            Console.WriteLine(toplam);*/

            int sayi1, sayi2;
            float toplam = 0;
            Console.WriteLine("iki sayi giriniz:");
            sayi1=Convert.ToInt32(Console.ReadLine());
            sayi2 = Convert.ToInt32(Console.ReadLine());

            for(int i = sayi1; i < sayi2; i++)
            {
                toplam += i;

            }
            Console.WriteLine(toplam);
            

        }
        
    }
    
}

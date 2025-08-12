using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vizeHazırlık
{
    internal class daire
    {
        public double pi;
        public int yaricap;
        public string renk;
        public daire() {
            pi = 3.14;
            Console.WriteLine("kurucu metot çalisti {0}", pi);

        }
        public daire(int yariCap)
        {
            this.yaricap = yariCap;
            Console.WriteLine("kurucu metot calıisti {0} ", yaricap);
        }

        public daire(int yariCap,string renk)
        {
            this.yaricap = yariCap;
            this.renk = renk;
            Console.WriteLine("kurucu metot calisti. {0} {1}", yaricap, renk);
        }
}
    
}

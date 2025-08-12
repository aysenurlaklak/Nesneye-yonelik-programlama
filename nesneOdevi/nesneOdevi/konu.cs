using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    internal class konu:kategori
    {
        private string Konu;

        public string KonuBilgisi
        {
            get { return Konu; }
            set { Konu = value; }
        }

        public konu() : base()
        {
            Console.Write("Lütfen kitabın konusunu yazınız: ");
            Konu = Console.ReadLine();
        }

    }
}

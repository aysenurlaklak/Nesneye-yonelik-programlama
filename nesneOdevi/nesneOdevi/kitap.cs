using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nesneOdevi
{
    internal class kitap
    {
        protected string kitapAdi;
        protected string yazarAdi;
        protected string kitapNo;

        public string KitapAdi 
        {
            get { return kitapAdi; }
            set { kitapAdi = value; }
        }
        public string YazarAdi 
        {
            get { return yazarAdi; }
            set { yazarAdi = value; }

        }
        public string KitapNo
        {
            get { return kitapNo; }
            set { kitapNo = value; }
        }

        public kitap()
        {
            Console.Write("Lütfen kitabın adını yazınız: ");
            kitapAdi = Console.ReadLine();

            Console.Write("Lütfen kitabın yazarını yazınız: ");
            yazarAdi = Console.ReadLine();
        }
    }
}

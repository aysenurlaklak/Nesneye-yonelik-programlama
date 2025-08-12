using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec13Or
{
    internal abstract class Calisan
    {
        public string İsim;
        public double maas;
        public int asgariUcret = 6000;

        public virtual void maasHesapla() 
        {
            maas = asgariUcret * 2;
        }

    }
}

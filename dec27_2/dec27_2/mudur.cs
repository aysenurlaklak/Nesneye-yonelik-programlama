using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27_2
{
    internal class mudur : kisi, ICalisabilen
    {
        public string calis()
        {
            return "idarecilik yapar";
            
        }
        public override string BilgiGoster()
        {

            return base.BilgiGoster();
        }
    }
}

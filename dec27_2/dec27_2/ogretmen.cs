using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dec27_2
{
    internal class ogretmen : kisi, ICalisabilen
    {
        public string calis()
        {
            return "ogretir";
            
        }
        public override string BilgiGoster()
        {

            return base.BilgiGoster();
        }
    }
}

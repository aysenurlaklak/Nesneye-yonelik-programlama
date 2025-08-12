using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace deneeee
{
    internal class Program
    {
        static void Main(string[] args)
        {

            lyrics l = new lyrics();
            Console.WriteLine(l.getSong("wednesday"));

            Console.ReadKey();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace deneeee
{
    internal class karakterler
    {
        public string sentences;
        public string[] words = { "will", "i", "my", "dance", "with", "above", "hands", "head" };
        public string[] chars = { ",", ".", "!", ";", " " };
        public virtual string getSong(string cn)
        {
            if (cn == "wednesday")
            {
                sentences = "wednesday-wednesday" + "\n";
            }
            if(cn=="game of thrones")
            {
                sentences = "game of thrones-lennister" + "\n";
            }
            return sentences;
        }
    }
}

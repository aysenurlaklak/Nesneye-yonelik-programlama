using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace deneeee
{
    internal class lyrics:karakterler
    {
        public override string getSong(string cn)
        {
            sentences = "";
            base.getSong(cn);
            if (cn == "wednesday")
            {
                sentences += words[1] + chars[4] + words[0] + chars[4] + words[3] + chars[0] + words[3] + chars[0] + words[3] + "\n";
                sentences += words[4] + chars[4] + words[2] + chars[4] + words[6] + chars[0] + words[6] + chars[0] + words[6] + "\n";
                return sentences;

            }
            else if(cn=="game of thrones")
            {
                sentences += words[2] + chars[4] + words[3] + chars[4] + words[5] + chars[0] + words[5] + chars[4] + words[2] + "\n";
                sentences += words[1] + chars[4] + words[2] + chars[3] + words[3] + chars[1] + words[3] + chars[1] + words[4] + "\n";
                return sentences;

            }
            else
            {
                return "no song available";
            }
        }
    }
}

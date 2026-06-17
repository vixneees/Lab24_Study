using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab24
{
    public class RipvanWinkle_Method
    {
        public string Encrypt(string text)
        {
            return new string(text.Reverse().ToArray());
        }
    }
}

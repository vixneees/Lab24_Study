using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab24
{
    public class Three_WAY
    {
        public string Encrypt(string text)
        {
            char[] arr = text.ToCharArray();

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = (char)(arr[i] + 3);
            }

            return new string(arr);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.Utils
{
    class A_Z
    {
        static public String az(string str)
        {

            StringBuilder sp = new StringBuilder();

            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] >= 'A' && str[i] <= 'Z')
                {
                    sp.Append((char)str[i] - 'A' + 1);
                }
                else
                {
                    sp.Append(str[i]);
                }
            }
            return sp.ToString();
        }

        static public char rebackaz(int i)
        {
            return (char)(i + 'A');
        }
    }
}

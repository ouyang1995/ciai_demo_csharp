using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.Utils
{
    class a_z
    {
        /// <summary>
        /// 将1~24转为A~Z
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 0-25转A-Z
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static char ConvetInt2Char(int i)
        {
            return (char)(i + 'A');
        }
    }
}

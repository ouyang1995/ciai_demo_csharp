using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.Utils
{
    public class Common
    {

        public string code { get; set; }
        public string msg { get; set; }

        public Common(string code, string msg)
        {
            this.code = code;
            this.msg = msg;
        }

        public static implicit operator int(Common v)
        {
            throw new NotImplementedException();
        }
    }
}

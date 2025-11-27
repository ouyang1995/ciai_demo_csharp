using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo
{
    public class GetterReturn
    {
        //状态名
        public string getName { set; get; }
        //状态值
        public string getValue { set; get; }

        public GetterReturn()
        {
        }
        public GetterReturn(string getName, string getValue)
        {
            this.getName = getName;
            this.getValue = getValue;
        }
    }
}

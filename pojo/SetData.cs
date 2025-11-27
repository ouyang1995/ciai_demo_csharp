using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo
{
    public class SetData
    {
        //设置属性方法名
        public string setName { get; set; }
        //设置属性参数
        public string setValue { get; set; }

        public SetData(string setName, string setValue)
        {
            this.setName = setName;
            this.setValue = setValue;
        }

        public SetData()
        {

        }

    }
}

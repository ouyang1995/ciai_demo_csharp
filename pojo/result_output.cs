using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.pojo
{
    public class result_output
    {
        //测量数据
        public ResultData resultData { set; get; }
        //在function_param中的string resultOutput
        public string name { set; get; }
    }
}

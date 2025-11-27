using System.Collections.Generic;
using TecanBio200Pro.pojo;

namespace Tecan200pro.WashtestImpl
{
    public class result_output_kinetic
    {
        //测量数据
        public List<ResultData> resultData { set; get; }
        //在function_param中的string resultOutput
        public string name { set; get; }
    }
}
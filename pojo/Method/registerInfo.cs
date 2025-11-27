using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo.Method
{
    public class registerInfo
    {
        public basicInfo basicInfo { set; get; }
        public advancedInfo advancedInfo { set; get; }

        public registerInfo()
        {
        }

        public registerInfo(basicInfo baseData, advancedInfo advancedData)
        {
            this.basicInfo = baseData;
            this.advancedInfo = advancedData;
        }
    }
}

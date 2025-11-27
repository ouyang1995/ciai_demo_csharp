using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo.HeartBeat
{
    public class HeartBeatInfo
    {
        public HeartBeatStatusEnum heartBeatStatus { set; get; }
        public DateTime heartBeatTime { set; get; }
    }
}

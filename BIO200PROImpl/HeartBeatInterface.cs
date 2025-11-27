using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecan200pro.pojo.HeartBeat;

namespace MicroplateWasher.WashtestImpl
{
    interface HeartBeatInterface
    {
        HeartBeatInfo GetHeartBeatInfo();
    }
}

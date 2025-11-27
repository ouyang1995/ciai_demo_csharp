using MicroplateWasher.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecan200pro;
using Tecan200pro.pojo.HeartBeat;

namespace MicroplateWasher.WashtestImpl
{
    class HeartBeatImpl : HeartBeatInterface
    {
        public HeartBeatInfo GetHeartBeatInfo()
        {
            HeartBeatInfo info = new HeartBeatInfo();
            if (ProcessUtil.ProcessStatus == false)
            {
                info.heartBeatStatus = HeartBeatStatusEnum.ControllerAbnormal;
                info.heartBeatTime = DateTime.Now.ToLocalTime();
                return info;
            }
            if (Program.isInitSuccess)
            {
                //设备端

            }
            else
            {
                info.heartBeatStatus = HeartBeatStatusEnum.EquipmentError;
                info.heartBeatTime = DateTime.Now.ToLocalTime();
                return info;
            }
            info.heartBeatStatus = HeartBeatStatusEnum.Normal;
            info.heartBeatTime = DateTime.Now.ToLocalTime();
            return info;
        }
    }
}

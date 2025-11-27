using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Washtest3.pojo.HeartBeat
{
    public enum equipmentHeartBeatStatusEnum
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 0,
        /// <summary>
        ///  异常
        /// </summary>
        CommunicationAbnormal = 1,
        /// <summary>
        /// 监测中
        /// </summary>
        Monitoring = 2,
        /// <summary>
        /// 设备异常
        /// </summary>
        EquipmentAbnormal = 3

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo.HeartBeat
{
    public enum HeartBeatStatusEnum
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 0,
        /// <summary>
        ///  控制端异常
        /// </summary>
        ControllerAbnormal = 1,
        /// <summary>
        /// 请求控制端状态超时
        /// </summary>
        ControllerOverTime = 2,
        /// <summary>
        /// 设备端异常(需要初始化)
        /// </summary>
        EquipmentAbnormal = 3,
        /// <summary>
        /// 设备端错误(需要重启)
        /// </summary>
        EquipmentError = 4,
        /// <summary>
        /// 请求设备状态超时
        /// </summary>
        EquipmentOverTime = 5,
        /// <summary>
        /// 监测中
        /// </summary>
        Monitoring = 6
    }
}

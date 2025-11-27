using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo.Method
{
    class EquipmentGetValue
    {
        public static equipmentGetInfo IsActivateChannel1 = new equipmentGetInfo("is_activate_channel1","是否启动通道1", "Is Activate Channel1", "boolean", null, "是否启动通道1");
        public static equipmentGetInfo IsActivateChannel2 = new equipmentGetInfo("is_activate_channel2", "是否启动通道2", "Is Activate Channel2", "boolean", null, "是否启动通道2");
        public static equipmentGetInfo IsActivateChannel3 = new equipmentGetInfo("is_activate_channel3", "是否启动通道3", "Is Activate Channel3", "boolean", null, "是否启动通道3");
        public static equipmentGetInfo IsActivateChannel4 = new equipmentGetInfo("is_activate_channel4", "是否启动通道4", "Is Activate Channel4", "boolean", null, "是否启动通道4");
        public static equipmentGetInfo IsActivateWaste1 = new equipmentGetInfo("is_activate_waste1", "是否启动废料通道1", "Is Activate Waste Channel1", "boolean", null, "是否启动排出1");
        public static equipmentGetInfo IsActivateWaste2 = new equipmentGetInfo("is_activate_waste2", "是否启动废料通道2", "Is Activate Waste Channel2", "boolean", null, "是否启动排出2");
        public static equipmentGetInfo IsEnableVACModule = new equipmentGetInfo("is_enable_vac_module", "是否启用真空模块", "Is Enable Vac Module", "boolean", null, "是否启用真空过滤模块");
        public static equipmentGetInfo BubbleSensorModeStatus = new equipmentGetInfo("bubble_sensor_mode_status","气泡传感器模式", "Bubble Sensor Mode Status", "string", "等级", "气泡传感器模式");
    }
}

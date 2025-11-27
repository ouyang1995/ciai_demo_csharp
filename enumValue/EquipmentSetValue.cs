using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo.Method
{
    class EquipmentSetValue
    {
        public static equipmentSetInfo ActivateChannel1 = new equipmentSetInfo("activate_channel1","激活通道1", "Activate Channel1", "switch", new List<string> {"true","false" }, null,"用于启动通道1");
        public static equipmentSetInfo ActivateChannel2 = new equipmentSetInfo("activate_channel2", "激活通道2", "Activate Channel2", "switch", new List<string> { "true", "false" }, null, "用于启动通道2");
        public static equipmentSetInfo ActivateChannel3 = new equipmentSetInfo("activate_channel3", "激活通道3", "Activate Channel3", "switch", new List<string> { "true", "false" }, null, "用于启动通道3");
        public static equipmentSetInfo ActivateChannel4 = new equipmentSetInfo("activate_channel4", "激活通道4", "Activate Channel4", "switch", new List<string> { "true", "false" }, null, "用于启动通道4");
        public static equipmentSetInfo ActivateWaste1 = new equipmentSetInfo("activate_waste1", "激活废料通道1", "Activate Waste1 Channel1", "switch", new List<string> { "true", "false" }, null, "用于启动排出1");
        public static equipmentSetInfo ActivateWaste2 = new equipmentSetInfo("activate_waste2", "激活废料通道2", "Activate Waste1 Channel2", "switch", new List<string> { "true", "false" }, null, "用于启动排出2");
        public static equipmentSetInfo EnableVACModule = new equipmentSetInfo("enable_vac_module", "启用真空模块", "Enable VAC Module", "switch", new List<string> { "true", "false" }, null, "当您启用真空过滤且模块未连接时，您可能会遇到严重问题,使用固件，所以不要这样做。");
        public static equipmentSetInfo BubbleSensorMode = new equipmentSetInfo("bubble_sensor_mode", "气泡传感器模式","Bubble Sensor Mode","select", new List<string> { "low","medium","high","off" } , "等级", "气泡传感器模式");
    }
}

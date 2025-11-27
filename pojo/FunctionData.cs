using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo
{
    public class FunctionData
    {
        //方法名 如:wash,shaker
        public string functionName;
        //指令id
        public string instructionId;
        //物料对象，里面取自己需要的字段即可
        public Labware labwareInfo;
        //设备名称，可为null
        public string equipmentName;
        //位置id
        public int nestId;
        //userId 可为null，一般用于拥有测量数据的设备
        public string userId;
        //taskId 可为null，一般用于拥有测量数据的设备
        public string taskId;
        public string taskName;
        //设备功能参数
        public object functionParam;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.pojo
{
    public class ResultData
    {

        //在function_param中的样品名称
        public string sample_name { set; get; }
        //任务id
        public string task_id { set; get; }
        //长度为2的数组 [8,12] 或者[16,24] 对应板大小
        public int[] size { set; get; }
        //用户id
        public string user_id { set; get; }
        //方法名，一般格式为 方法名,参数：参数数值,参数：参数数值 这样来实现
        public string method { set; get; }
        //设备名称
        public string equipment_name { set; get; }
        //开始时间
        public string start_time { set; get; }
        //结束时间
        public string end_time { set; get; }
        //温度
        public double temperature { set; get; }
        //测量范围 大小8x12 或者16x24 若需要测量则为1 不需要则为0
        public List<List<int>> mask { set; get; }
        //测量数据 大小对应mask
        public double[,] value { set; get; }
        //偏移量大小对应mask
        public double[,] stdev { set; get; }

        public ResultData()
        {
        }

        public ResultData(string sample_name, string task_id, int[] size, string user_id, string method, string equipment_name, string start_time, string end_time, double temperature, List<List<int>> mask, double[,] value, double[,] stdev)
        {
            this.sample_name = sample_name;
            this.task_id = task_id;
            this.size = size;
            this.user_id = user_id;
            this.method = method;
            this.equipment_name = equipment_name;
            this.start_time = start_time;
            this.end_time = end_time;
            this.temperature = temperature;
            this.mask = mask;
            this.value = value;
            this.stdev = stdev;
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}

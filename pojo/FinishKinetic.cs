using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecan200pro.WashtestImpl;

namespace TecanBio200Pro.pojo
{
    public class FinishKinetic
    {
        //完成状态，finish,error
        public string completion { set; get; }
        //错误信息，打印异常信息，若completion为 error 则不为null
        public string errorMsg { set; get; }
        //指令id
        public string instructionId { set; get; }
        //位置id
        public int nestId { set; get; }
        //用于拥有测量数据的设备，可为null
        public List<result_output_kinetic> resultOutput { set; get; }
        public FinishKinetic()
        {
        }

        public FinishKinetic(string completion, string error_msg, string instruction_id, int nest_id, List<result_output_kinetic> result_output)
        {
            this.completion = completion;
            this.errorMsg = error_msg;
            this.instructionId = instruction_id;
            this.nestId = nest_id;
            this.resultOutput = result_output;
        }
    }
}

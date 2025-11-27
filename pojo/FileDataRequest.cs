using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.pojo
{
    public class FileDataRequest
    {
        public List<FileData> functionParam { get; set; }
        public string userId { get; set; }
        public string taskId { get; set; }
        public string taskName { get; set; }

        public FileDataRequest()
        {
        }

        public FileDataRequest(List<FileData> functionParam, string userId, string taskId, string taskName)
        {
            this.functionParam = functionParam;
            this.userId = userId;
            this.taskId = taskId;
            this.taskName = taskName;
        }
    }
}

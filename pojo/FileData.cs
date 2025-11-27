using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.pojo
{
    public class FileData
    {
        //上传目的地，文件对象名称/云文件路径
        public string file_sign { get; set; }

        //文件归属，1:文件对象，2: 云文件
        public int file_ascription { get; set; }

        //文件对象类型,1:文件，2:文件夹
        public int file_type { get; set; }

        //文件上传方式，1: 新增或覆盖，2: 新增或append，3: 新增或重命名
        public int file_options { get; set; }

        //本机地址，上传的源地址
        public string local_path { get; set; }

        public int is_output { get; set; }

        public FileData()
        {
        }
        public FileData(string file_sign, int file_ascription, int file_type, int file_options, string local_path, int is_output)
        {
            this.file_sign = file_sign;
            this.file_ascription = file_ascription;
            this.file_type = file_type;
            this.file_options = file_options;
            this.local_path = local_path;
            this.is_output = is_output;
        }

    }
}

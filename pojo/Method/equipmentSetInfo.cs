using System.Collections.Generic;

namespace Tecan200pro.pojo.Method
{
    public class equipmentSetInfo
    {
        //属性名
        public string setName { get; set; }
        //属性标题 中文名
        public string setTitleCN { get; set; }
        //属性标题 英文名
        public string setTitleEN { get; set; }
        //属性输入框参数如 input select
        public string setType { get; set; }
        //输入选择范围 如input 0-60 填[0,60],如float其中0-60 填[0,60,0.1],0.1为取值单位 如select "low","medium","high","off"则为["low","medium","high","off"]  
        public List<string> setValue { get; set; }
        //属性单位 如%,mm,cm
        public string setUnit { get; set; }
        //属性描述
        public string setDescription { get; set; }

        public equipmentSetInfo()
        {

        }

        public equipmentSetInfo(string setName, string setTitleCN, string setTitleEN, string setType, List<string> setValue, string setUnit, string setDescription)
        {
            this.setName = setName;
            this.setTitleCN = setTitleCN;
            this.setTitleEN = setTitleEN;
            this.setType = setType;
            this.setValue = setValue;
            this.setUnit = setUnit;
            this.setDescription = setDescription;
        }
    }
}



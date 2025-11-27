using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.pojo.Method
{
    public class equipmentEnterAndExit
    {
        //进入方法名称
        public string enterMethodName { get; set; }
        //进入方法值
        public string enterMethodValue { get; set; }
        //进入方法描述
        public string enterMethodDescription { get; set; }
        //退出方法名称
        public string exitMethodName { get; set; }
        //退出方法值
        public string exitMethodValue { get; set; }
        //退出方法描述
        public string exitMethodDescription { get; set; }
        public equipmentEnterAndExit()
        {

        }

        public equipmentEnterAndExit(string enterMethodName, string enterMethodValue, string enterMethodDescription, string exitMethodName, string exitMethodValue, string exitMethodDescription)
        {
            this.enterMethodName = enterMethodName;
            this.enterMethodValue = enterMethodValue;
            this.enterMethodDescription = enterMethodDescription;
            this.exitMethodName = exitMethodName;
            this.exitMethodValue = exitMethodValue;
            this.exitMethodDescription = exitMethodDescription;
        }
    }
}

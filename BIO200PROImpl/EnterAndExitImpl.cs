using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Tecan200pro.enumValue;
using Tecan200pro.pojo;

namespace Tecan200pro.WashtestImpl
{
    class EnterAndExitImpl : EnterAndExitInterface
    {
        public static NLog.Logger _logger = LogManager.GetCurrentClassLogger();
        public Finish RunInAndOut(EnterOrExitData inAndOutData)
        {
            string a = null;
            if (inAndOutData.EnterOrExitValue != null)
            {
                a = inAndOutData.EnterOrExitValue.ToString();
            }
            JavaScriptSerializer js = new JavaScriptSerializer();
            Finish returnData = new Finish();
            try
            {
                if (!Program.isInitSuccess)
                {
                    throw new Exception("设备初始化失败，请重启控制端");
                }
                if (inAndOutData.EnterOrExitName.Equals(MethodName.MovePlateIn))
                {
                    _logger.Info("准备执行入板功能");
                    //Fill in according to the instructions in your interface document
                    Thread.Sleep(1000);
                    _logger.Info("执行入板功能完成");
                }
                if (inAndOutData.EnterOrExitName.Equals(MethodName.MovePlateOut))
                {
                    _logger.Info("准备执行出板功能");
                    //Fill in according to the instructions in your interface document
                    Thread.Sleep(1000);
                    _logger.Info("执行出板功能完成");
                }
                returnData.completion = "finish";
                returnData.errorMsg = "";
                _logger.Info("准备发送数据" + returnData.ToString());

                return returnData;
            }catch(Exception e)
            {
                returnData.completion = "error";
                returnData.errorMsg = e.Message;
                _logger.Info("准备发送数据" + returnData.ToString());
                _logger.Error("初始化失败！,请重启控制端" + e.Message);
                return returnData;
            }
        }
    }
}

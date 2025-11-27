using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using TecanBio200Pro.Utils;
using Tecan200pro.enumValue;
using Tecan200pro.pojo;
using static Tecan200pro.WashtestImpl.FunctionImpl;

namespace Tecan200pro.WashtestImpl
{
    class operationImpl : OperationInterface
    {

        public static NLog.Logger _logger = LogManager.GetCurrentClassLogger();
        public void RunDebug(object debugData1)
        {
            OperationData debugData = (OperationData)debugData1;

            _logger.Info("准备解析对象");
            string a = null;
            if (debugData.operationParam != null)
            {
                a = debugData.operationParam.ToString();
            }
            JavaScriptSerializer js = new JavaScriptSerializer();
            Finish returnData = new Finish();
            try
            {
                if (!Program.isInitSuccess)
                {
                    throw new Exception("设备初始化失败，请重启控制端");
                }
                if (debugData.operationName.Equals(MethodName.MovePlateIn))
                {
                    _logger.Info("准备执行入板功能");
                    //Fill in according to the instructions in your interface document
                    Thread.Sleep(1000);
                    _logger.Info("执行入板功能完成");
                }
                if (debugData.operationName.Equals(MethodName.MovePlateOut))
                {
                    _logger.Info("准备执行出板功能");
                    //Fill in according to the instructions in your interface document
                    Thread.Sleep(1000);
                    _logger.Info("执行出板功能完成");
                }

                if (debugData.operationName.Equals("shaking"))
                {
                    _logger.Info("准备执行shaking功能");
                    var shaking = JsonConvert.DeserializeObject<ShakingInput>(debugData.operationParam.ToString());
                    //Fill in according to the instructions in your interface document
                    _logger.Info("执行shaking功能完成");
                }

                if (debugData.operationName.Equals("od"))
                {
                    _logger.Info("准备执行optical_absorption测量功能");
                    //Fill in according to the instructions in your interface document
                    _logger.Info("执行optical_absorption测量功能完成 路径: ");
                }
                if (debugData.operationName.Equals("fl"))
                {
                    _logger.Info("准备执行fluo荧光测量功能");
                    //Fill in according to the instructions in your interface document
                    _logger.Info("执行fluo荧光测量功能完成 路径: ");

                }
                returnData.completion = "finish";
                returnData.errorMsg = "";
                _logger.Info("准备发送数据" + returnData.ToString());

            }
            catch (Exception e)
            {
                _logger.Error("初始化失败！,请重启控制端" + e.Message);
                returnData.completion = "error";
                returnData.errorMsg = e.Message;
                _logger.Error("执行调试错误," + e.Message);
            }
        }
    }
}

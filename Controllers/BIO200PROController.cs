
using MicroplateWasher.WashtestImpl;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;
using Tecan200pro.pojo;
using Tecan200pro.pojo.HeartBeat;
using Tecan200pro.pojo.Method;
using Tecan200pro.Utils;
using Tecan200pro.WashtestImpl;

namespace Tecan200pro.Controllers
{
    public class BIO200PROController : ApiController
    {
        public static NLog.Logger _logger = LogManager.GetCurrentClassLogger();
        [HttpPost]
        public Result<string> Function(FunctionData functionData)
        {
            _logger.Info("请求成功");
            FunctionInterface functionInterface = new FunctionImpl();
            Thread thread = new Thread(functionInterface.RunMethod);
            thread.IsBackground = true;
            thread.Start(functionData);
            return Result<string>.success();
        }


        [HttpGet]
        public Result<List<GetterReturn>> Get()
        {
            _logger.Info("请求成功");
            return Result< List<GetterReturn>>.success();
        }

        [HttpPost]
        public Result<string> Set(List<SetData> setData)
        {
            _logger.Info("请求成功");
     
            return Result<string>.success();
        }

        [HttpPost]
        public Result<string> Operation(OperationData operationData)
        {
            _logger.Info("请求成功");
            try
            {
                OperationInterface operationInterface = new operationImpl();
                Thread thread = new Thread(operationInterface.RunDebug);
                thread.IsBackground = true;
                thread.Start(operationData);
                return Result<string>.success();
            }
            catch
            {
                return Result<string>.failed();
            }
        }

        [HttpPost]
        public Result<Finish> EnterAndExit(EnterOrExitData enterOrExitData)
        {
            _logger.Info("请求成功");
            EnterAndExitInterface enterAndExitInterface = new EnterAndExitImpl();

            return Result<Finish>.success(enterAndExitInterface.RunInAndOut(enterOrExitData));
        }


        [HttpGet]
        public Result<registerInfo> Info()
        {
            _logger.Info("请求成功");
            RegisterInfoInterface registerInfoInterface = new RegisterInfoImpl();
            registerInfo r = registerInfoInterface.GetRegisterInfo();
            JavaScriptSerializer js = new JavaScriptSerializer();
            Console.WriteLine(js.Serialize(r));
            return Result<registerInfo>.success(r);
        }
        [HttpGet]
        public Result<HeartBeatInfo> HeartBeat()
        {
            _logger.Info("请求成功");
            HeartBeatInterface heartBeatInterface = new HeartBeatImpl();
            HeartBeatInfo h = heartBeatInterface.GetHeartBeatInfo();
            return Result<HeartBeatInfo>.success(h);
        }
    }
}

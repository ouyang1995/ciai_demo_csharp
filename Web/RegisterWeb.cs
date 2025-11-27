using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.SelfHost;

namespace Tecan200pro.Web
{
    class RegisterWeb
    {
        public static NLog.Logger _logger = LogManager.GetCurrentClassLogger();
        public static void RegisterWebApi(string url)
        {
            try
            {
                HttpSelfHostConfiguration config = new HttpSelfHostConfiguration(url);
                config.Routes.MapHttpRoute(name: "DefaultApi",
                                          routeTemplate: "{action}",
                                          defaults: new { 
                                              controller = "BIO200PRO",
                                              id = RouteParameter.Optional });
                using (var sever = new HttpSelfHostServer(config))
                {
                    sever.OpenAsync().Wait();
                    _logger.Info("Web服务已开启");
                    Console.Read();
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Web服务异常"+ex.Message);
                Console.WriteLine(ex.Message);
            }
        }
    }
}

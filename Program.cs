using MicroplateWasher.Utils;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NLog;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using TecanBio200Pro.Utils;
using TecanBio200Pro.Utils.XmlRW;
using TecanBio200Pro.XmlObject.Root1;
using Tecan200pro.Config;
using Tecan200pro.Utils;
using Tecan200pro.Web;

namespace Tecan200pro
{
	class Program
	{
		public static NLog.Logger _logger = LogManager.GetCurrentClassLogger();
		public static bool isInitSuccess=true;
		public static SynchronizationContext _mainThreadSynContext;
		//酶标仪IP
		public static String hostip = "http://localhost:12345";
		//This is used to pre-configure your startup items
		static void Main(string[] args)
		{
			try
			{
				_mainThreadSynContext = SynchronizationContext.Current;
				if (_mainThreadSynContext == null)
				{
					_mainThreadSynContext = new SynchronizationContext();
				}
				foreach (string arg in args)
				{
					Console.WriteLine(arg);
				}
				// //This is used to pre-configure your startup items

				Configure.readFileConfig();
				Thread thread = new Thread(ProcessUtil.checkProcess);
				thread.IsBackground = true;
				thread.Start(Process.GetCurrentProcess());
     

				RegisterWeb.RegisterWebApi(hostip);
				_logger.Info("初始化成功！");
				Console.ReadKey();
			}catch(Exception e)
            {
				isInitSuccess = false;
				_logger.Error("初始化失败！,请重启控制端"+e.Message);
				Console.ReadKey();
			}
		}
	}
}

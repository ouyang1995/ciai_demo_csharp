using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MicroplateWasher.Utils
{
    internal class ProcessUtil
    {
        public static bool ProcessStatus = true;
        /// <summary>
        /// 判断指定进程状态（是否正常运行）
        /// </summary>
        /// <param name="p"></param>
        /// <returns>
        /// 进程状态正常：true
        /// 进程卡死：false
        /// </returns>
        public static void checkProcess(Object p1)
        {
            Process p = (Process)p1;
            while (true)
            {
                if (p != null)
                {
                    //判断进程是否响应（进程是否整体卡死）
                    if (p.Responding)
                    {
                        //指定进程的总线程数
                        int thSumCount = p.Threads.Count;
                        //指定进程的无响应线程数
                        int suspendCount = 0;
                        foreach (ProcessThread t in p.Threads)
                        {
                            //进程处于等待状态
                            if (t.ThreadState == System.Diagnostics.ThreadState.Wait)
                            {
                                //等待原因为挂起
                                if (t.WaitReason == ThreadWaitReason.Suspended)
                                    suspendCount++;
                            }
                        }
                        //除了一个监测线程都挂起了
                        if (thSumCount > 1 && thSumCount == suspendCount + 1)
                        {
                            ProcessStatus = false;
                        }
                        //进程及其中线程响应中
                        ProcessStatus = true;
                    }
                    else
                    {
                        ProcessStatus = false;
                    }
                }
                else
                {
                    ProcessStatus = false;
                }
                Thread.Sleep(2000);
            }
        }
    }
}

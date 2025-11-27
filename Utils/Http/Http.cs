using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace Tecan200pro.Utils.Http
{
    class Http
    {
        public static string serviceip = "http://192.168.11.149:15151";
        public static string PostUrl(object o)
        {
            try
            {
                string postData = JsonConvert.SerializeObject(o);

                string result = "";

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(serviceip);

                req.Method = "POST";

                req.Timeout = 60000;//设置请求超时时间，单位为毫秒

                req.ContentType = "application/json";

                byte[] data = Encoding.UTF8.GetBytes(postData);

                req.ContentLength = data.Length;

                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(data, 0, data.Length);

                    reqStream.Close();
                }

                HttpWebResponse resp = (HttpWebResponse)req.GetResponse();

                Stream stream = resp.GetResponseStream();

                //获取响应内容
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    result = reader.ReadToEnd();
                }

                return result;
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }
}

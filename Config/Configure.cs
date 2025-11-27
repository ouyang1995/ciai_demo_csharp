using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecan200pro.Utils;
using Tecan200pro.Utils.Http;

namespace Tecan200pro.Config
{
    class Configure
    {
        public static void readFileConfig()
        {
            YML y = new YML(new DirectoryInfo("../").FullName + "config\\application.yml");
            Program.hostip = "http://localhost:"+y.read("server.port", null);
            Http.serviceip = y.read("server.serviceip", null);
        }
    }
}

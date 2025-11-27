using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tecan200pro.pojo;

namespace Tecan200pro.WashtestImpl
{
    interface EnterAndExitInterface
    {
        Finish RunInAndOut(EnterOrExitData inAndOutData);
    }
}

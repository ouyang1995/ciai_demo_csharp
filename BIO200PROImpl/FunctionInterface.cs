using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.WashtestImpl
{
    interface FunctionInterface
    {
        void RunMethod(object methodData);
        void RunSimulationMethod(object methodData);

    }
}

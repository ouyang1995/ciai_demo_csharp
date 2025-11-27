using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.pojo
{
    public class Bio200proOpticalObsorptionKinetic
    {
        public List<string> resultOutput { get; set; }
        public string plateSize { get; set; }
        public List<List<int>> mask { get; set; }
        //0否 1是
        public string is_temperature { get; set; }

        public float temperature_value { get; set; }

        public KineticCycle kinetic_cycle { get; set; }

        //是否震动 1是 0否
        public string shaking { get; set; }

        public ShakingSetting shaking_setting { get; set; }

        public AbsorbanceSetting absorbance_setting {get; set; }

    }
}

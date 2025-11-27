using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root3;

namespace TecanBio200Pro.XmlObject.Root2
{
    public class TecanMeasurementShaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute(AttributeName ="class")]
        public string Class;
        [System.Xml.Serialization.XmlElement(ElementName = "MeasurementManualCycle")]
        public MeasurementManualCycleShaking measurementManualCycle;
        [System.Xml.Serialization.XmlElement(ElementName = "MeasurementInfo")]
        public MeasurementInfo measurementInfo;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root8;

namespace TecanBio200Pro.XmlObject.Root7
{
    public class MeasurementKineticShaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string loops;
        [System.Xml.Serialization.XmlAttribute()]
        public string timeSpan;
        [System.Xml.Serialization.XmlAttribute()]
        public string maxDeviation;
        [System.Xml.Serialization.XmlAttribute()]
        public string duration;
        [System.Xml.Serialization.XmlAttribute()]
        public string useDuration;
        [System.Xml.Serialization.XmlElement(ElementName = "Shaking")]
        public Shaking shaking;
        [System.Xml.Serialization.XmlElement(ElementName = "Well")]
        public Well well;
        [System.Xml.Serialization.XmlElement(ElementName = "CustomData")]
        public CustomData customData;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root7;

namespace TecanBio200Pro.XmlObject.Root6
{
    public class MeasurementAbsorbanceShaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string mode;
        [System.Xml.Serialization.XmlAttribute()]
        public string type;
        [System.Xml.Serialization.XmlAttribute()]
        public string name;
        [System.Xml.Serialization.XmlAttribute()]
        public string longname;
        [System.Xml.Serialization.XmlAttribute()]
        public string description;
        [System.Xml.Serialization.XmlElement(ElementName = "MeasurementKinetic")]
        public MeasurementKineticShaking measurementKinetic;
    }
}

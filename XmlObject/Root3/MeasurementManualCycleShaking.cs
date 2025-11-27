using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root4;

namespace TecanBio200Pro.XmlObject.Root3
{
    public class MeasurementManualCycleShaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string number;
        [System.Xml.Serialization.XmlAttribute()]
        public string type;
        [System.Xml.Serialization.XmlElement(ElementName = "CyclePlate")]
        public CyclePlateShaking cyclePlate;
    }
}

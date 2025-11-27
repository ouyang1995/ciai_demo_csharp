using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root9;

namespace TecanBio200Pro.XmlObject.Root8
{
    public class Well
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string auto;
        [System.Xml.Serialization.XmlElement(ElementName = "MeasurementReading")]
        public MeasurementReading measurementReading;
    }
}

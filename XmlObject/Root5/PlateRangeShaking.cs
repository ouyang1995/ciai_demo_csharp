using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root6;

namespace TecanBio200Pro.XmlObject.Root5
{
    public class PlateRangeShaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string range;
        [System.Xml.Serialization.XmlAttribute()]
        public string auto;
        [System.Xml.Serialization.XmlElement(ElementName = "Temperature")]
        public Temperature temperature;
        [System.Xml.Serialization.XmlElement(ElementName = "MeasurementAbsorbance")]
        public MeasurementAbsorbanceShaking measurementAbsorbance;
    }
}

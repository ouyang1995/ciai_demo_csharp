using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root10;

namespace TecanBio200Pro.XmlObject.Root9
{
    public class MeasurementReading
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string name;
        [System.Xml.Serialization.XmlAttribute()]
        public string refID;
        [System.Xml.Serialization.XmlAttribute()]
        public string refName;
        [System.Xml.Serialization.XmlAttribute()]
        public string beamDiameter;
        [System.Xml.Serialization.XmlAttribute()]
        public string beamGridType;
        [System.Xml.Serialization.XmlAttribute()]
        public string beamGridSize;
        [System.Xml.Serialization.XmlAttribute()]
        public string beamEdgeDistance;
        [System.Xml.Serialization.XmlElement(ElementName = "ReadingLabel")]
        public ReadingLabel readingLabel;
    }
}

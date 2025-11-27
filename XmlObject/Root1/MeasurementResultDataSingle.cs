using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TecanBio200Pro.XmlObject.Root2;

namespace TecanBio200Pro.XmlObject.Root1
{
    [XmlRoot(ElementName = "MeasurementResultData")]
    public class MeasurementResultDataSingle
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string Date;
        [System.Xml.Serialization.XmlElement(ElementName = "Section")]
        public SectionSingle section;
    }
}

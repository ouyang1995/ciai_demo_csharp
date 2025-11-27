using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TecanBio200Pro.XmlObject.Root2;

namespace TecanBio200Pro.XmlObject.Root1
{
    [XmlRoot(Namespace = "tecan.at.schema.documents", ElementName = "TecanFile")]
    public class MethodStrip_AbsorbanceShakingSctrip
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string fileformat;
        [System.Xml.Serialization.XmlAttribute()]
        public string fileversion;
        [System.Xml.Serialization.XmlElement(ElementName = "FileInfo")]
        public FileInfo fileInfo;
        [System.Xml.Serialization.XmlElement(ElementName = "TecanMeasurement")]
        public TecanMeasurementShaking tecanMeasurement;
    }
}

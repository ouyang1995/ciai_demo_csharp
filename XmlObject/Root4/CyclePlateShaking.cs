using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root5;

namespace TecanBio200Pro.XmlObject.Root4
{
    public class CyclePlateShaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string file;
        [System.Xml.Serialization.XmlAttribute()]
        public string plateWithCover;
        [System.Xml.Serialization.XmlElement(ElementName = "PlateRange")]
        public PlateRangeShaking plateRange;
    }
}

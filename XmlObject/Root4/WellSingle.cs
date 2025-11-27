using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root5;

namespace TecanBio200Pro.XmlObject.Root4
{
    public class WellSingle
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string Pos;

        [System.Xml.Serialization.XmlAttribute()]
        public string Type;

        [System.Xml.Serialization.XmlElement(ElementName = "Single")]
        public SingleMode singleMode;
    }
}

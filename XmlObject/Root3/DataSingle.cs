using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root4;

namespace TecanBio200Pro.XmlObject.Root3
{
    public class DataSingle
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string Cycle;

        [System.Xml.Serialization.XmlAttribute()]
        public string Temperature;

        [System.Xml.Serialization.XmlAttribute()]
        public string Time_Start;

        [System.Xml.Serialization.XmlElement(ElementName = "Well")]
        public List<WellSingle> wells;
    }
}

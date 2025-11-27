using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root6
{
    public class Temperature
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string module;
        [System.Xml.Serialization.XmlAttribute()]
        public string temperature;
        [System.Xml.Serialization.XmlAttribute(AttributeName = "switch")]
        public string Switch;
    }
}

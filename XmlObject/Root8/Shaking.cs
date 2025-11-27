using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root8
{
    public class Shaking
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string mode;
        [System.Xml.Serialization.XmlAttribute()]
        public string time;
        [System.Xml.Serialization.XmlAttribute()]
        public string frequency;
        [System.Xml.Serialization.XmlAttribute()]
        public string amplitude;
        [System.Xml.Serialization.XmlAttribute()]
        public string maxDeviation;
        [System.Xml.Serialization.XmlAttribute()]
        public string settleTime;
    }
}

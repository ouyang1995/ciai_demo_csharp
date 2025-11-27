using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root11
{
    public class ReadingTime
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string integrationTime;
        [System.Xml.Serialization.XmlAttribute()]
        public string lagTime;
        [System.Xml.Serialization.XmlAttribute()]
        public string readDelay;
        [System.Xml.Serialization.XmlAttribute()]
        public string flash;
        [System.Xml.Serialization.XmlAttribute()]
        public string dark;
        [System.Xml.Serialization.XmlAttribute()]
        public string excitationTime;
    }
}

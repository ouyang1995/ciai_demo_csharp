using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root2
{
    public class FileInfo
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string type;
        [System.Xml.Serialization.XmlAttribute()]
        public string instrument;
        [System.Xml.Serialization.XmlAttribute()]
        public string version;
        [System.Xml.Serialization.XmlAttribute()]
        public string createdFrom;
        [System.Xml.Serialization.XmlAttribute()]
        public string createdAt;
        [System.Xml.Serialization.XmlAttribute()]
        public string createdWith;
        [System.Xml.Serialization.XmlAttribute()]
        public string description;
    }
}

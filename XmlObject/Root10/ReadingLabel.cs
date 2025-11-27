using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root11;

namespace TecanBio200Pro.XmlObject.Root10
{
    public class ReadingLabel
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string name;
        [System.Xml.Serialization.XmlAttribute()]
        public string scanType;
        [System.Xml.Serialization.XmlAttribute()]
        public string refID;
        [System.Xml.Serialization.XmlElement(ElementName = "ReadingSettings")]
        public ReadingSettings readingSettings;
        [System.Xml.Serialization.XmlElement(ElementName = "ReadingTime")]
        public ReadingTime readingTime;
        [System.Xml.Serialization.XmlElement(ElementName = "ReadingFilter")]
        public ReadingFilter readingFilter;
    }
}

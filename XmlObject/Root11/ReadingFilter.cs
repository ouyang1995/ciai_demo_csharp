using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root11
{
    public class ReadingFilter
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string type;
        [System.Xml.Serialization.XmlAttribute()]
        public string wavelength;
        [System.Xml.Serialization.XmlAttribute()]
        public string bandwidth;
        [System.Xml.Serialization.XmlAttribute()]
        public string attenuation;
        [System.Xml.Serialization.XmlAttribute()]
        public string usage;
    }
}

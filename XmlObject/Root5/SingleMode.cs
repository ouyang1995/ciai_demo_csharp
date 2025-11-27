using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root5
{
    public class SingleMode
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string LabelId;
        [System.Xml.Serialization.XmlAttribute()]
        public string Status;
        [System.Xml.Serialization.XmlText]
        public string Value;
    }
}

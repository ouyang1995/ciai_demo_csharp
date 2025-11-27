using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root4
{
    public class Parameter
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string Name;
        [System.Xml.Serialization.XmlAttribute()]
        public string Value;
        [System.Xml.Serialization.XmlAttribute()]
        public string Unit;
    }
}

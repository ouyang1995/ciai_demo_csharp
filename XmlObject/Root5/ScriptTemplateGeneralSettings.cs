using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.XmlObject.Root5
{
    public class ScriptTemplateGeneralSettings
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlAttribute()]
        public string Title;
        [System.Xml.Serialization.XmlAttribute()]
        public string Group;
        [System.Xml.Serialization.XmlAttribute()]
        public string Info;
        [System.Xml.Serialization.XmlAttribute()]
        public string Image;
    }
}

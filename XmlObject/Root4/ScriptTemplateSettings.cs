using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root5;

namespace TecanBio200Pro.XmlObject.Root4
{
    public class ScriptTemplateSettings
    {
        [System.Xml.Serialization.XmlAttribute()]
        public string id;
        [System.Xml.Serialization.XmlElement(ElementName = "ScriptTemplateGeneralSettings")]
        public ScriptTemplateGeneralSettings scriptTemplateGeneralSettings;
        [System.Xml.Serialization.XmlElement(ElementName = "ScriptTemplateDescriptionSettings")]
        public ScriptTemplateDescriptionSettings scriptTemplateDescriptionSettings;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root4;

namespace TecanBio200Pro.XmlObject.Root3
{
    public class Parameters
    {
        [System.Xml.Serialization.XmlElement(ElementName = "Parameter")]
        public List<Parameter> parameter;
    }
}

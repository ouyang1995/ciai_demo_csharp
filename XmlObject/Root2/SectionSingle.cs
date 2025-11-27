using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecanBio200Pro.XmlObject.Root3;

namespace TecanBio200Pro.XmlObject.Root2
{
    public class SectionSingle
    {
        [System.Xml.Serialization.XmlElement(ElementName = "Parameters")]
        public Parameters parameters;
        [System.Xml.Serialization.XmlElement(ElementName = "Data")]
        public List<DataSingle> datas;

    }
}

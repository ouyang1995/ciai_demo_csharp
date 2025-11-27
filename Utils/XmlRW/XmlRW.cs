using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace TecanBio200Pro.Utils.XmlRW
{
    public class XmlRW
    {
        public static XmlQualifiedName[] xmlQualifiedNames = new XmlQualifiedName[1];
        public static object Read(string path,Type type)
        {
            System.Xml.Serialization.XmlSerializer reader =
            new System.Xml.Serialization.XmlSerializer(type, "http://www.w3.org/2001/XMLSchema-instance");
            System.IO.StreamReader file = new System.IO.StreamReader(path);
            object result = reader.Deserialize(file);
            return result;
        }

        public static object ReadResult(string path, Type type)
        {
            System.Xml.Serialization.XmlSerializer reader =
            new System.Xml.Serialization.XmlSerializer(type);
            System.IO.StreamReader file = new System.IO.StreamReader(path);
            object result = reader.Deserialize(file);
            return result;
        }

        public static string Write(object result,Type type)
        {
            System.Xml.Serialization.XmlSerializer writer =
            new System.Xml.Serialization.XmlSerializer(type);

            var path = "result.xml";

            System.IO.FileStream file1 = System.IO.File.Create(path);


            xmlQualifiedNames[0] = new XmlQualifiedName("xsi", "http://www.w3.org/2001/XMLSchema-instance");

            XmlSerializerNamespaces serializerNamespaces = new System.Xml.Serialization.XmlSerializerNamespaces(xmlQualifiedNames);


            writer.Serialize(file1, result, serializerNamespaces
                );
            file1.Close();

            StringWriter stringWriter = new StringWriter();
            writer.Serialize(stringWriter, result, serializerNamespaces);
            string xmlContent = stringWriter.ToString();
            // 手动插入 schemaLocation 属性
            string schemaLocation = "tecan.at.schema.documents Main.xsd";
            xmlContent = xmlContent.Replace(
                "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"",
                "xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"" + schemaLocation + "\""
            );

            xmlContent = xmlContent.Replace("encoding=\"utf-16\"", "encoding=\"UTF-8\"");
            // 写入文件
            File.WriteAllText(path, xmlContent, Encoding.UTF8);
            xmlContent = xmlContent.Replace("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", "");
            xmlContent = xmlContent.Replace("\r\n", "");
            return xmlContent;
        }
    }
}

using System.Collections.Generic;
using System.Xml.Linq;

namespace XmlComparator.Models
{
    public class XmlMerger
    {
        public string Merge(List<SettingItem> settings)
        {
            var newDoc = new XDocument(
                new XElement("configuration", // Assuming a root element
                    new XElement("userSettings", // Assuming a parent element
                        new XElement("XmlComparator.Properties.Settings", // Assuming a settings element
                            settings.Select(s =>
                                new XElement("setting",
                                    new XAttribute("name", s.Name),
                                    new XAttribute("serializeAs", "String"),
                                    new XElement("value", s.FinalValue)
                                )
                            )
                        )
                    )
                )
            );

            return newDoc.ToString();
        }
    }
}

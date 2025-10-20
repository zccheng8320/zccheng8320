using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace XmlComparator.Models
{
    public class XmlComparer
    {
        public List<SettingItem> Compare(string xmlContent1, string xmlContent2)
        {
            var doc1 = XDocument.Parse(xmlContent1);
            var doc2 = XDocument.Parse(xmlContent2);

            var settings1 = doc1.Descendants("setting")
                                .ToDictionary(
                                    s => s.Attribute("name")?.Value,
                                    s => s.Element("value")?.Value
                                );

            var settings2 = doc2.Descendants("setting")
                                .ToDictionary(
                                    s => s.Attribute("name")?.Value,
                                    s => s.Element("value")?.Value
                                );

            var allKeys = settings1.Keys.Union(settings2.Keys).Where(k => k != null).ToList();

            var result = new List<SettingItem>();

            foreach (var key in allKeys)
            {
                settings1.TryGetValue(key, out var value1);
                settings2.TryGetValue(key, out var value2);

                if (value1 != value2)
                {
                    result.Add(new SettingItem
                    {
                        Name = key,
                        Value1 = value1,
                        Value2 = value2,
                        FinalValue = value2 ?? value1 // Default to value2, if null, use value1
                    });
                }
            }

            return result;
        }
    }
}

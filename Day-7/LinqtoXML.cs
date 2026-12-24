#:property PublishAot=false

using System.Xml;
using System.Xml.Linq;
using System.Linq;

public class Program
{
    static void Main()
    {
        var xmlService = new XmlService();
        var results = xmlService.GetTopCsStudentFromXml();        
    }
}

public class XmlService
{
    private readonly XDocument document;
    public XmlService()
    {
        document = GetXmlData();
    }

    XDocument GetXmlData()
    {
        string xmlData = """
                <Students>
                    <Student Dept="CS"><Name>Aarav</Name><GPA>8.9</GPA></Student>
                    <Student Dept="CS"><Name>Priya</Name><GPA>9.4</GPA></Student>
                    <Student Dept="ECE"><Name>Rohan</Name><GPA>7.2</GPA></Student>
                </Students>
                """;

        return XDocument.Parse(xmlData);
    }

    public List<string> GetTopCsStudentFromXml()
    {
        return [.. document.Descendants("Student")
                        .Where(x => (string?)x.Attribute("Dept") == "CS" && 
                                    (double)x.Element("GPA")! > 8.5)
                        .OrderByDescending(x => (double)x.Element("GPA")!)
                        .Select(x => (string?)x.Element("Name"))];
    }
    
}
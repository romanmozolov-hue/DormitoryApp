using System.Globalization;
using System.Xml;
using DormitoryApp.Models;

namespace DormitoryApp.Strategies;

public class SaxSearchStrategy : IXmlSearchStrategy
{
    public string Name => "SAX (XmlReader)";
    public string LastQuery { get; private set; } = "";

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria criteria)
    {
        LastQuery = "Потокове читання XmlReader; кожен <student> перевіряється " +
                    $"умовами: {criteria.Describe()}";

        var result = new List<Student>();
        var settings = new XmlReaderSettings
        {
            IgnoreComments = true,
            IgnoreWhitespace = true,
            DtdProcessing = DtdProcessing.Prohibit
        };

        Student? current = null;
        Residence? residence = null;
        string? element = null;

        using var reader = XmlReader.Create(xmlPath, settings);
        while (reader.Read())
        {
            switch (reader.NodeType)
            {
                case XmlNodeType.Element:
                    element = reader.Name;
                    if (element == "student")
                    {
                        current = new Student();
                        if (reader.HasAttributes)
                        {
                            while (reader.MoveToNextAttribute())
                            {
                                current.Attributes[reader.Name] = reader.Value;
                                if (reader.Name == "id") current.Id = reader.Value;
                            }
                            reader.MoveToElement();
                        }
                    }
                    else if (element == "residence")
                    {
                        residence = new Residence();
                    }
                    break;

                case XmlNodeType.Text:
                    if (current == null) break;
                    string text = reader.Value.Trim();
                    switch (element)
                    {
                        case "fullName": current.FullName = text; break;
                        case "faculty": current.Faculty = text; break;
                        case "department": current.Department = text; break;
                        case "course":
                            int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int course);
                            current.Course = course;
                            break;
                        case "hostel": if (residence != null) residence.Hostel = text; break;
                        case "room": if (residence != null) residence.Room = text; break;
                        case "checkIn": if (residence != null) residence.CheckIn = ParseDate(text); break;
                        case "checkOut": if (residence != null) residence.CheckOut = ParseDate(text); break;
                    }
                    break;

                case XmlNodeType.EndElement:
                    if (reader.Name == "residence" && current != null && residence != null)
                    {
                        current.Residences.Add(residence);
                        residence = null;
                    }
                    else if (reader.Name == "student")
                    {
                        if (current != null && criteria.Matches(current))
                            result.Add(current);
                        current = null;
                    }
                    element = null;
                    break;
            }
        }
        return result;
    }

    private static DateTime? ParseDate(string text) =>
        DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var d) ? d : null;
}

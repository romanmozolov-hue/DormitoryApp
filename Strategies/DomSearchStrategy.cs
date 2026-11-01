using System.Globalization;
using System.Xml;
using DormitoryApp.Models;

namespace DormitoryApp.Strategies;

public class DomSearchStrategy : IXmlSearchStrategy
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZАБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
    private static readonly string Lower = Upper.ToLowerInvariant();

    public string Name => "DOM (XmlDocument)";
    public string LastQuery { get; private set; } = "";

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria criteria)
    {
        string xpath = BuildXPath(criteria);
        LastQuery = xpath;

        var doc = new XmlDocument();
        doc.Load(xmlPath);

        var result = new List<Student>();
        XmlNodeList? nodes = doc.SelectNodes(xpath);
        if (nodes == null) return result;

        foreach (XmlNode node in nodes)
            if (node is XmlElement el)
                result.Add(ParseStudent(el));
        return result;
    }

    private static string BuildXPath(SearchCriteria c)
    {
        var predicates = new List<string>();

        if (c.HasFullName)
        {
            string lowered = c.FullName!.Trim().ToLowerInvariant();
            predicates.Add($"contains(translate(fullName, '{Upper}', '{Lower}'), {Literal(lowered)})");
        }
        if (c.HasFaculty) predicates.Add($"faculty = {Literal(c.Faculty!.Trim())}");
        if (c.HasDepartment) predicates.Add($"department = {Literal(c.Department!.Trim())}");
        if (c.Course.HasValue)
            predicates.Add($"course = {c.Course.Value.ToString(CultureInfo.InvariantCulture)}");

        var residence = new List<string>();
        if (c.HasHostel) residence.Add($"hostel = {Literal(c.Hostel!.Trim())}");
        if (c.DateFrom.HasValue)
            residence.Add($"number(translate(checkIn, '-', '')) >= {c.DateFrom.Value:yyyyMMdd}");
        if (c.DateTo.HasValue)
            residence.Add($"number(translate(checkIn, '-', '')) <= {c.DateTo.Value:yyyyMMdd}");
        if (residence.Count > 0)
            predicates.Add($"residence[{string.Join(" and ", residence)}]");

        string xpath = "/dormitory/student";
        if (predicates.Count > 0)
            xpath += "[" + string.Join(" and ", predicates) + "]";
        return xpath;
    }

    private static string Literal(string value)
    {
        if (!value.Contains('\'')) return $"'{value}'";
        if (!value.Contains('"')) return $"\"{value}\"";
        var parts = value.Split('\'').Select(p => $"'{p}'");
        return "concat(" + string.Join(", \"'\", ", parts) + ")";
    }

    private static Student ParseStudent(XmlElement el)
    {
        var s = new Student
        {
            Id = el.GetAttribute("id"),
            FullName = el.SelectSingleNode("fullName")?.InnerText.Trim() ?? "",
            Faculty = el.SelectSingleNode("faculty")?.InnerText.Trim() ?? "",
            Department = el.SelectSingleNode("department")?.InnerText.Trim() ?? ""
        };
        int.TryParse(el.SelectSingleNode("course")?.InnerText.Trim(), NumberStyles.Integer,
            CultureInfo.InvariantCulture, out int course);
        s.Course = course;

        foreach (XmlAttribute a in el.Attributes)
            s.Attributes[a.Name] = a.Value;

        XmlNodeList? residences = el.SelectNodes("residence");
        if (residences != null)
        {
            foreach (XmlNode r in residences)
            {
                s.Residences.Add(new Residence
                {
                    Hostel = r.SelectSingleNode("hostel")?.InnerText.Trim() ?? "",
                    Room = r.SelectSingleNode("room")?.InnerText.Trim() ?? "",
                    CheckIn = ParseDate(r.SelectSingleNode("checkIn")?.InnerText),
                    CheckOut = ParseDate(r.SelectSingleNode("checkOut")?.InnerText)
                });
            }
        }
        return s;
    }

    private static DateTime? ParseDate(string? text) =>
        DateTime.TryParseExact(text?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var d) ? d : null;
}

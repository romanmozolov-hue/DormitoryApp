using System.Globalization;
using System.Xml.Linq;
using DormitoryApp.Models;

namespace DormitoryApp.Strategies;

public class LinqSearchStrategy : IXmlSearchStrategy
{
    public string Name => "LINQ to XML";
    public string LastQuery { get; private set; } = "";

    public IReadOnlyList<Student> Search(string xmlPath, SearchCriteria c)
    {
        XDocument doc = XDocument.Load(xmlPath);
        IEnumerable<XElement> query = doc.Root?.Elements("student") ?? Enumerable.Empty<XElement>();
        var text = new List<string> { "doc.Root.Elements(\"student\")" };

        if (c.HasFullName)
        {
            string name = c.FullName!.Trim();
            query = query.Where(s => ((string?)s.Element("fullName") ?? "")
                .Contains(name, StringComparison.OrdinalIgnoreCase));
            text.Add($".Where(s => s.fullName.Contains(\"{name}\", ignoreCase))");
        }
        if (c.HasFaculty)
        {
            string faculty = c.Faculty!.Trim();
            query = query.Where(s => (string?)s.Element("faculty") == faculty);
            text.Add($".Where(s => s.faculty == \"{faculty}\")");
        }
        if (c.HasDepartment)
        {
            string department = c.Department!.Trim();
            query = query.Where(s => (string?)s.Element("department") == department);
            text.Add($".Where(s => s.department == \"{department}\")");
        }
        if (c.Course.HasValue)
        {
            int course = c.Course.Value;
            query = query.Where(s => (int?)s.Element("course") == course);
            text.Add($".Where(s => s.course == {course})");
        }
        if (c.HasResidenceFilter)
        {
            query = query.Where(s => s.Elements("residence").Any(r => c.ResidenceMatches(ParseResidence(r))));
            text.Add($".Where(s => s.residence.Any(r => /* {DescribeResidence(c)} */))");
        }

        text.Add(".Select(ParseStudent)");
        LastQuery = string.Concat(text);

        return query.Select(ParseStudent).ToList();
    }

    private static string DescribeResidence(SearchCriteria c)
    {
        var parts = new List<string>();
        if (c.HasHostel) parts.Add($"hostel == {c.Hostel!.Trim()}");
        if (c.DateFrom.HasValue) parts.Add($"checkIn >= {c.DateFrom:yyyy-MM-dd}");
        if (c.DateTo.HasValue) parts.Add($"checkIn <= {c.DateTo:yyyy-MM-dd}");
        return string.Join(" && ", parts);
    }

    private static Residence ParseResidence(XElement r) => new()
    {
        Hostel = ((string?)r.Element("hostel") ?? "").Trim(),
        Room = ((string?)r.Element("room") ?? "").Trim(),
        CheckIn = ParseDate((string?)r.Element("checkIn")),
        CheckOut = ParseDate((string?)r.Element("checkOut"))
    };

    private static Student ParseStudent(XElement el)
    {
        var s = new Student
        {
            Id = (string?)el.Attribute("id") ?? "",
            FullName = ((string?)el.Element("fullName") ?? "").Trim(),
            Faculty = ((string?)el.Element("faculty") ?? "").Trim(),
            Department = ((string?)el.Element("department") ?? "").Trim(),
            Course = (int?)el.Element("course") ?? 0
        };
        foreach (XAttribute a in el.Attributes())
            s.Attributes[a.Name.LocalName] = a.Value;
        s.Residences.AddRange(el.Elements("residence").Select(ParseResidence));
        return s;
    }

    private static DateTime? ParseDate(string? text) =>
        DateTime.TryParseExact(text?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var d) ? d : null;
}

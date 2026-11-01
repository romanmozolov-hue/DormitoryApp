using System.Globalization;
using System.Xml.Linq;
using DormitoryApp.Models;

namespace DormitoryApp.Services;

public static class XmlValuesProvider
{
    public static XmlValues Load(string xmlPath)
    {
        XDocument doc = XDocument.Load(xmlPath);
        var students = doc.Root?.Elements("student") ?? Enumerable.Empty<XElement>();
        var comparer = StringComparer.Create(new CultureInfo("uk-UA"), ignoreCase: true);

        List<string> Distinct(IEnumerable<string?> source) => source
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!.Trim())
            .Distinct()
            .OrderBy(v => v, comparer)
            .ToList();

        return new XmlValues
        {
            DormitoryName = (string?)doc.Root?.Attribute("name") ?? "",
            Faculties = Distinct(students.Select(s => (string?)s.Element("faculty"))),
            Departments = Distinct(students.Select(s => (string?)s.Element("department"))),
            Courses = students
                .Select(s => (int?)s.Element("course"))
                .Where(v => v.HasValue)
                .Select(v => v!.Value)
                .Distinct()
                .OrderBy(v => v)
                .Select(v => v.ToString(CultureInfo.InvariantCulture))
                .ToList(),
            Hostels = students
                .SelectMany(s => s.Elements("residence"))
                .Select(r => (string?)r.Element("hostel"))
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => v!.Trim())
                .Distinct()
                .OrderBy(v => int.TryParse(v, out int n) ? n : int.MaxValue)
                .ToList()
        };
    }
}

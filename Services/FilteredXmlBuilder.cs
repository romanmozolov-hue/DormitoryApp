using System.Globalization;
using System.Xml.Linq;
using DormitoryApp.Models;

namespace DormitoryApp.Services;

public static class FilteredXmlBuilder
{
    public static XDocument Build(IEnumerable<Student> students, string dormitoryName)
    {
        var root = new XElement("dormitory", new XAttribute("name", dormitoryName));

        foreach (Student s in students)
        {
            var el = new XElement("student");
            foreach (var attr in s.Attributes)
                el.Add(new XAttribute(attr.Key, attr.Value));

            el.Add(new XElement("fullName", s.FullName));
            el.Add(new XElement("faculty", s.Faculty));
            el.Add(new XElement("department", s.Department));
            el.Add(new XElement("course", s.Course.ToString(CultureInfo.InvariantCulture)));

            foreach (Residence r in s.Residences)
            {
                el.Add(new XElement("residence",
                    new XElement("hostel", r.Hostel),
                    new XElement("room", r.Room),
                    new XElement("checkIn", Date(r.CheckIn)),
                    new XElement("checkOut", Date(r.CheckOut))));
            }
            root.Add(el);
        }
        return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
    }

    private static string Date(DateTime? d) =>
        d.HasValue ? d.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "";
}

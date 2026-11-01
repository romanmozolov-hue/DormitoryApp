using System.Text;
using DormitoryApp.Models;

namespace DormitoryApp.Services;

public static class ResultFormatter
{
    public static string Format(IReadOnlyList<Student> students)
    {
        if (students.Count == 0) return "Нічого не знайдено.";

        var sb = new StringBuilder();
        int i = 1;
        foreach (Student s in students)
        {
            sb.AppendLine($"{i++}. {s.FullName} [{s.Id}]");
            sb.AppendLine($"   Факультет: {s.Faculty}");
            sb.AppendLine($"   Кафедра: {s.Department}");
            sb.AppendLine($"   Курс: {s.Course}");
            foreach (Residence r in s.Residences)
                sb.AppendLine($"   Проживання: {r}");
            if (s.Attributes.Count > 0)
            {
                string attrs = string.Join(", ", s.Attributes.Select(a => $"{a.Key}={a.Value}"));
                sb.AppendLine($"   Атрибути ({s.Attributes.Count}): {attrs}");
            }
            sb.AppendLine();
        }
        sb.AppendLine($"Усього знайдено: {students.Count}");
        return sb.ToString();
    }
}
